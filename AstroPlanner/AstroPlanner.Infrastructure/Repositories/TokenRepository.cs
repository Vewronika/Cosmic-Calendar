using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Security;
using AstroPlanner.Domain;
using InternalVisibleTo;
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

        public async Task<UserRefreshToken?> GetRefreshTokenAsync(string token, ulong userId)
        {
            return await _context.UserRefreshTokens.FirstOrDefaultAsync(r => r.Token == token && r.UserId == userId);
        }

        public async Task<List<UserRefreshToken>> GetTokensByUserIdAsync(ulong userId)
        {
            return await _context.UserRefreshTokens.Where(u => u.UserId == userId).ToListAsync();
        }

        public async Task RemoveAllTokensForUserAsync(IList<UserRefreshToken> tokens)
        {
            _context.UserRefreshTokens.RemoveRange(tokens);
        }
        public async Task<UserRefreshToken?> GetRefreshTokenAsync(string token) 
            => await _context.UserRefreshTokens.FirstOrDefaultAsync(u => u.Token == token);
    }
}
