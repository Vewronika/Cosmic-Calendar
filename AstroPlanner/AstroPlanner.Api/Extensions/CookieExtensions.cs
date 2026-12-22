namespace AstroPlanner.Api.Extensions
{
    public static class CookieExtensions
    {
        public static void AppendRefreshTokenCookie(this IResponseCookies cookies, string refreshToken, IConfiguration configuration)
        {
            var expirationDaysStr = configuration["Jwt:RefreshTokenExpirationDays"];
            if (!double.TryParse(expirationDaysStr, out double expirationDays))
            {
                expirationDays = 1;
            }

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(expirationDays)
            };

            cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
    }
}
