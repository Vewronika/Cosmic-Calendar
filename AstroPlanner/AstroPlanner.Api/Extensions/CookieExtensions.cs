using AstroPlanner.Infrastructure.Configurations.Settings;

namespace AstroPlanner.Api.Extensions
{
    public static class CookieExtensions
    {
        public static void AppendRefreshTokenCookie(this IResponseCookies cookies, string refreshToken, JwtSettings jwtSettings)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(jwtSettings.RefreshTokenExpirationDays)
            };

            cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
    }
}
