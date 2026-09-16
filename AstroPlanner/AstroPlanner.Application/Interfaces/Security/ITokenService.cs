using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Security
{
    public interface ITokenService
    {
        string GenerateAccessToken(ulong userId);
        string GenerateRefreshToken();
    }
}
