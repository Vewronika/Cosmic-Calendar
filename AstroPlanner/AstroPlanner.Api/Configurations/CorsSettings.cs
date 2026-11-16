using System.ComponentModel.DataAnnotations;

namespace AstroPlanner.Api.Configurations
{
    public class CorsSettings
    {
        public const string SectionName = "CorsSettings";
        public const string PolicyName = "AllowReactApp";
        [Required(ErrorMessage = "The AllowedOrigins section cannot be missing.")]
        [MinLength(1, ErrorMessage = "You must provide at least one allowed origin URL.")]
        public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
    }
}
