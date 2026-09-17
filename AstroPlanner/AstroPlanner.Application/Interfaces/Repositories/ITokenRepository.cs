using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Repositories
{
    public interface ITokenRepository
    {
        Task<UserRefreshToken?> GetRefreshTokenByTokenAsync(string token, ulong userId);
        Task AddRefreshTokenAsync(UserRefreshToken token);
        Task RotateRefreshTokenAsync(UserRefreshToken oldToken, UserRefreshToken newToken);
        Task RevokeAllTokensForUserAsync(ulong userId);
    }
}
