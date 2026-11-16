using System.ComponentModel.DataAnnotations;

namespace AstroPlanner.Infrastructure.Configurations.Settings
{
    public class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        [Required(ErrorMessage = "JWT Secret Key is required.")]
        [MinLength(32, ErrorMessage = "The Secret Key must be at least 32 characters long.")]
        public string SecretKey { get; set; } = string.Empty;

        [Required(ErrorMessage = "JWT Issuer is required.")]
        public string Issuer { get; set; } = string.Empty;

        [Required(ErrorMessage = "JWT Audience is required.")]
        public string Audience { get; set; } = string.Empty;

        [Range(1, 120, ErrorMessage = "Access token expiration must be between 1 and 120 minutes.")]
        public int AccessTokenExpirationMinutes { get; set; } = 15;

        [Range(1, 365, ErrorMessage = "Refresh token expiration must be between 1 and 365 days.")]
        public int RefreshTokenExpirationDays { get; set; } = 7;
    }
}
