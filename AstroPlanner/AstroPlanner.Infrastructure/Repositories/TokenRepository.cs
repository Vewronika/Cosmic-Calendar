using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Infrastructure.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly AstroPlannerDbContext _context;
        public TokenRepository(AstroPlannerDbContext context)
        {
            _context = context;
        }
        public async Task AddRefreshTokenAsync(UserRefreshToken token)
        {
            await _context.UserRefreshTokens.AddAsync(token);
        }

        public async Task<UserRefreshToken?> GetRefreshTokenByTokenAsync(string token)
        {
            return await _context.UserRefreshTokens.FirstOrDefaultAsync(r => r.Token == token);
        }

        public Task UpdateRefreshTokenAsync(UserRefreshToken token)
        {
            throw new NotImplementedException();
        }
    }
}
