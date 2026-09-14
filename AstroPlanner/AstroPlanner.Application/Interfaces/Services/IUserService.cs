using AstroPlanner.Domain;
using AstroPlanner.Application.DTOs;
using System.Collections.Generic;
using System.Text;
using AstroPlanner.Application.DTOs.Requests;

namespace AstroPlanner.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserDTO> GetUserByIdAsync(ulong id);
        Task RegisterUserAsync(RegisterUserRequestDTO request);
        Task<UserDTO> LoginUserAsync(LoginRequestDTO request);
    }
}
