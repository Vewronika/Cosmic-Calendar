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
        private readonly ITokenService _tokenService;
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

        public async Task RotateRefreshTokenAsync(UserRefreshToken oldToken, UserRefreshToken newToken)
        {
            oldToken.IsRevoked = true;
            oldToken.ReplacedByToken = newToken.Token;

            _context.UserRefreshTokens.Update(oldToken);
            await _context.UserRefreshTokens.AddAsync(newToken);
        }

        public async Task RevokeAllTokensForUserAsync(ulong userId)
        {
            var activeTokens = await _context.UserRefreshTokens.Where(u =>  (u.UserId == userId && u.IsRevoked == false)).ToListAsync();

            foreach(var token in activeTokens)
            {
                token.IsRevoked = true;
            }

            _context.UserRefreshTokens.UpdateRange(activeTokens);
        }
    }
}
