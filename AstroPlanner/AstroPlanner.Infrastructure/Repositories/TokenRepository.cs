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

        public Task GetRefreshTokenByAcessTokenAsync(string token)
        {
            throw new NotImplementedException();
        }

        public Task UpdateRefreshTokenAsync(UserRefreshToken token)
        {
            throw new NotImplementedException();
        }
    }
}
