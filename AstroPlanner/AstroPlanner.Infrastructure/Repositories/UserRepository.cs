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


        public async Task<User?> GetUserByIdAsync(ulong id)
        {
            return await _context.Users.Where(u => u.UserId == id).FirstOrDefaultAsync();
        }
    }
}
