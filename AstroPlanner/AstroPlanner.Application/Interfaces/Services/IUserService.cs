using AstroPlanner.Domain;
using System
    using AstroPlanner.Application.DTOs;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserDTO> GetUserByIdAsync(ulong id);
    }
}
