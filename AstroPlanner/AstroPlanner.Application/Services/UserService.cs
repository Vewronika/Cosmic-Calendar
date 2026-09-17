using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.DTOs.Requests;
using AstroPlanner.Application.DTOs.Responses;
using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Security;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Mappings;
using AstroPlanner.Domain;
using System.Security.Cryptography;

namespace AstroPlanner.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly ITokenRepository _tokenRepository;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            ITokenRepository tokenRepository
            )
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _tokenRepository = tokenRepository;
        }

        public async Task<UserDTO> GetUserByIdAsync(ulong id)
        {
            User user = await _userRepository.GetUserByIdAsync(id)
                ?? throw new KeyNotFoundException($"User with ID {id} was not found.");

            return user.ToDTO();
        }

        public async Task<(LoginResponseDTO Response, string RefreshToken)> RegisterUserAsync(RegisterUserRequestDTO request)
        {
            var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);
            if (existingUser != null)
            {
                throw new ArgumentException($"A user with the email '{request.Email}' already exists.");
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


            string accessToken = _tokenService.GenerateAccessToken(newUser.UserId);
            string refreshTokenString = _tokenService.GenerateRefreshToken();

            var newRefreshToken = new UserRefreshToken
            {
                UserId = newUser.UserId,
                Token = refreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(1),
                IsRevoked = false
            };

            await _tokenRepository.AddRefreshTokenAsync(newRefreshToken);
            await _userRepository.SaveChangesAsync();

            var responce = new LoginResponseDTO
            {
                User = newUser.ToDTO(),
                AccessToken = accessToken
            };

            return (responce, refreshTokenString);
        }

        public async Task<(LoginResponseDTO responce, string refreshToken)> LoginUserAsync(LoginRequestDTO request)
        {
            var user = await _userRepository.GetUserByEmailAsync(request.Email);

            if (user == null) 
                throw new ArgumentException($"Invalid authentication credentials.");

            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash)) 
                throw new ArgumentException($"Invalid authentication credentials.");

            string accessToken = _tokenService.GenerateAccessToken(user.UserId);


            string refreshTokenString = _tokenService.GenerateRefreshToken();

            var newRefreshToken = new UserRefreshToken
            {
                UserId = user.UserId,
                Token = refreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(1),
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
            UserRefreshToken? currentToken = await _tokenRepository.GetRefreshTokenByTokenAsync(token, userId);

            if (currentToken == null) throw new ArgumentException("Invalid token");

            if (currentToken.IsRevoked || currentToken.ReplacedByToken != null)
            {
                await _tokenRepository.RevokeAllTokensForUserAsync(userId);
                await _userRepository.SaveChangesAsync();

                throw new ArgumentException("Security breach detected. Please log in again.");
            }

            if (!currentToken.IsActive) throw new ArgumentException("Session has been expired");

            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found.");


            string newAcessToken = _tokenService.GenerateAccessToken(user.UserId);
            DateTime expiresAt = DateTime.UtcNow.AddMinutes(15);


            string newRfreshTokenString = _tokenService.GenerateRefreshToken();

            var newRefreshToken = new UserRefreshToken
            {
                UserId = userId,
                Token = newRfreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(1),
                IsRevoked = false,
                ReplacedByToken = null
            };

            await _tokenRepository.RotateRefreshTokenAsync(currentToken, newRefreshToken);

            await _userRepository.SaveChangesAsync();

            var loginResponse = new LoginResponseDTO
            {
                User = user.ToDTO(),
                AccessToken = newAcessToken
            };

            return (loginResponse, newRfreshTokenString);
        }

    }
}
