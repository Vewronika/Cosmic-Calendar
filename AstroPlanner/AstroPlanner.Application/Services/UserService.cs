using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.DTOs.Requests;
using AstroPlanner.Application.DTOs.Responses;
using AstroPlanner.Application.Configurations.Settings;
using AstroPlanner.Application.Exceptions;
using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Security;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Mappings;
using AstroPlanner.Domain;
using Microsoft.Extensions.Options;

namespace AstroPlanner.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly ITokenRepository _tokenRepository;
        private readonly JwtSettings _jwtSettings;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            ITokenRepository tokenRepository,
            IOptions<JwtSettings> jwtOptions
            )
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _tokenRepository = tokenRepository;
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<UserDTO> GetUserByIdAsync(ulong id)
        {
            User user = await _userRepository.GetUserByIdAsync(id)
                ?? throw new KeyNotFoundException($"User with ID {id} was not found.");

            return user.ToDTO();
        }

        public async Task RegisterUserAsync(RegisterUserRequestDTO request)
        {
            var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);
            if (existingUser != null)
            {
                throw new ConflictException($"A user with the email '{request.Email}' already exists.");
            }

            string passwordHash = _passwordHasher.HashPassword(request.Password);

            var newUser = request.ToEntity(passwordHash);

            var primaryLocation = newUser.Locations.FirstOrDefault();
            if (primaryLocation != null && primaryLocation.Latitude.HasValue && primaryLocation.Longitude.HasValue)
            {
                double lat = (double)primaryLocation.Latitude.Value;
                double lon = (double)primaryLocation.Longitude.Value;

                string calculatedTimeZone = GeoTimeZone.TimeZoneLookup.GetTimeZone(lat, lon).Result;
                primaryLocation.TimeZoneName = calculatedTimeZone;
            }

            await _userRepository.AddUserAsync(newUser);
            await _userRepository.SaveChangesAsync();
        }

        public async Task<(LoginResponseDTO responce, string refreshToken)> LoginUserAsync(LoginRequestDTO request)
        {
            var user = await _userRepository.GetUserByEmailAsync(request.Email);

            if (user == null) 
                throw new InvalidCredentialsException($"Invalid authentication credentials.");

            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash)) 
                throw new InvalidCredentialsException($"Invalid authentication credentials.");

            string accessToken = _tokenService.GenerateAccessToken(user.UserId);


            string refreshTokenString = _tokenService.GenerateRefreshToken();

            var newRefreshToken = new UserRefreshToken
            {
                UserId = user.UserId,
                Token = refreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                IsRevoked = false
            };

            await _tokenRepository.AddRefreshTokenAsync(newRefreshToken);
            await _userRepository.SaveChangesAsync();

            var responce = new LoginResponseDTO
            {
                User = user.ToDTO(),
                AccessToken = accessToken
            };

            return (responce, refreshTokenString);

        }

        public async Task<(LoginResponseDTO responce, string refreshToken)> RefreshSessionAsync(string token, ulong userId)
        {
            UserRefreshToken? currentRefreshToken = await _tokenRepository.GetRefreshTokenAsync(token, userId);

            if (currentRefreshToken == null)
            {
                throw new InvalidSessionException("Session is invalid or expired. Please sign in again.");
            }

            if (currentRefreshToken.IsRevoked || currentRefreshToken.ReplacedByToken != null)
            {
                List<UserRefreshToken> tokens = await _tokenRepository.GetTokensByUserIdAsync(userId);
                await _tokenRepository.RemoveAllTokensForUserAsync(tokens);
                await _userRepository.SaveChangesAsync();

                throw new InvalidSessionException("Session is invalid or expired. Please sign in again.");
            }

            if (!currentRefreshToken.IsActive)
            {
                throw new InvalidSessionException("Session is invalid or expired. Please sign in again.");
            }

            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidSessionException("Session is invalid or expired. Please sign in again.");
            }


            string newAcessToken = _tokenService.GenerateAccessToken(user.UserId);

            string newRfreshTokenString = _tokenService.GenerateRefreshToken();

            var newRefreshToken = new UserRefreshToken
            {
                UserId = userId,
                Token = newRfreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                IsRevoked = false,
                ReplacedByToken = null
            };

            currentRefreshToken.IsRevoked = true;
            currentRefreshToken.ReplacedByToken = newRefreshToken.Token;

            await _tokenRepository.AddRefreshTokenAsync(newRefreshToken);
            await _userRepository.SaveChangesAsync();

            var loginResponse = new LoginResponseDTO
            {
                User = user.ToDTO(),
                AccessToken = newAcessToken
            };

            return (loginResponse, newRfreshTokenString);
        }

        public async Task LogoutAsync(string refreshToken)
        {
            var token = await _tokenRepository.GetRefreshTokenAsync(refreshToken);
            if (token == null) return;

            token.IsRevoked = true;
            await _userRepository.SaveChangesAsync();
        }

    }
}
