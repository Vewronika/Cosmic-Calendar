using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Repositories
{
    public interface ITokenRepository
    {
        Task GetRefreshTokenByAcessTokenAsync(string token);
        Task AddRefreshTokenAsync(UserRefreshToken token);
        Task UpdateRefreshTokenAsync(UserRefreshToken token);
    }
}
