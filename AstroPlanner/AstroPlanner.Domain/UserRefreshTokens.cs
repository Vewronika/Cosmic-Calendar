namespace AstroPlanner.Domain
{
    public class UserRefreshToken
    {
        public ulong UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; } = false;
        public string? ReplacedByToken { get; set; }
        public bool IsActive => !IsRevoked && DateTime.UtcNow < ExpiresAt;
    }
}
