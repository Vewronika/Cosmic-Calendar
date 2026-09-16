using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Repositories
{
    public interface ITokenRepository
    {
        Task GetRefreshTokenByAcessTokenAsync(string token, ulong userId);
        Task AddRefreshTokenAsync(UserRefreshToken token);
        Task RotateRefreshTokenAsync(UserRefreshToken token);
    }
}
