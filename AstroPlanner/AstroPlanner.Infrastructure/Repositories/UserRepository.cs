using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AstroPlannerDbContext _context;
        public UserRepository(AstroPlannerDbContext context)
        {
            _context = context;
        }

        private async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


        public async Task<User?> GetUserByIdAsync(ulong id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await SaveChangesAsync();
        }
    }
}
