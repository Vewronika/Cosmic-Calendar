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

        public async Task<UserRefreshToken?> GetRefreshTokenByTokenAsync(string token, ulong userId)
        {
            return await _context.UserRefreshTokens.FirstOrDefaultAsync(r => (r.Token == token && r.UserId == userId));
        }

        public Task RotateRefreshTokenAsync(UserRefreshToken token)
        {
            throw new NotImplementedException();
        }
    }
}
