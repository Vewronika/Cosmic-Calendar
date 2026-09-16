using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Infrastructure.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        public Task AddRefreshTokenAsync(UserRefreshToken token)
        {
            throw new NotImplementedException();
        }

        public Task GetRefreshTokenByAcessTokenAsync(string token, ulong userId)
        {
            throw new NotImplementedException();
        }

        public Task RotateRefreshTokenAsync(UserRefreshToken token)
        {
            throw new NotImplementedException();
        }
    }
}
