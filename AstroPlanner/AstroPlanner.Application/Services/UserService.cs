using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using AstroPlanner.Domain;
using AstroPlanner.Application.Mappings;

namespace AstroPlanner.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository) { _userRepository = userRepository;  }

        public async Task<UserDTO> GetUserByIdAsync(ulong id)
        {
            User user = await _userRepository.GetUserByIdAsync(id) 
                ?? throw new KeyNotFoundException($"User with ID {id} was not found.");

            return user.ToDTO();
        } 

    }
}
