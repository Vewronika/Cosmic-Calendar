using AstroPlanner.Application.DTOs;
using AstroPlanner.Application.DTOs.Requests;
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

        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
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
        }

        public async Task<UserDTO> LoginUserAsync(LoginRequestDTO request)
        {
            var user = await _userRepository.GetUserByEmailAsync(request.Email);

            if (user == null) 
                throw new ArgumentException($"Invalid authentication credentials.");

            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash)) 
                throw new ArgumentException($"Invalid authentication credentials.");

            return user.ToDTO();

        }

    }
}
