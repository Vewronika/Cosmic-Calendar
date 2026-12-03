using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AstroPlanner.Api.Extensions
{
    public static class ControllerExtensions
    {
        public static ulong? GetUserIdFromExpiredToken(this ControllerBase controller, string accessToken, IConfiguration configuration)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var secretKey = configuration["Jwt:SecretKey"]
                ?? throw new InvalidOperationException("JWT Key not configured.");

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false
            };

            try
            {
                var principal = tokenHandler.ValidateToken(accessToken, validationParameters, out _);

                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                  ?? principal.FindFirst("nameid")?.Value;

                if (!string.IsNullOrEmpty(userIdClaim) && ulong.TryParse(userIdClaim, out ulong parsedId))
                {
                    return parsedId;
                }

                return null;
            }
            catch (SecurityTokenException)
            {
                return null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
