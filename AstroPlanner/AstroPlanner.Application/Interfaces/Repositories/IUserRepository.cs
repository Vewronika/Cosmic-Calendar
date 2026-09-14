using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByIdAsync(ulong id);
        Task<User?> GetUserByEmailAsync(string email);
        Task AddUserAsync(User user);
    }
}
