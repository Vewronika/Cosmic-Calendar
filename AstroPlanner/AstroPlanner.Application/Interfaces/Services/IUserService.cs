using AstroPlanner.Domain;
using AstroPlanner.Application.DTOs;
using System.Collections.Generic;
using System.Text;
using AstroPlanner.Application.DTOs.Requests;
using AstroPlanner.Application.DTOs.Responses;

namespace AstroPlanner.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserDTO> GetUserByIdAsync(ulong id);
        Task<(LoginResponseDTO Response, string RefreshToken)> RegisterUserAsync(RegisterUserRequestDTO request);
        Task<(LoginResponseDTO responce, string refreshToken)> LoginUserAsync(LoginRequestDTO request);
        Task<(LoginResponseDTO responce, string refreshToken)> RefreshSessionAsync(string token, ulong userID);

    }
}
