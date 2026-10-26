namespace AstroPlanner.Api.Configurations
{
    public class CorsSettings
    {
        public const string SectionName = "CorsSettings";
        public const string PolicyName = "AllowReactApp";
        public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
    }
}
