using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using AstroPlanner.Application.Configurations.Settings;

namespace AstroPlanner.Api.Extensions
{
    public static class ControllerExtensions
    {
        public static ulong? GetUserIdFromExpiredToken(this ControllerBase controller, string accessToken, JwtSettings jwtSettings)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,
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
