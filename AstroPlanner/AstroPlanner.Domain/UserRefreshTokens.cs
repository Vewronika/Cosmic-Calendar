namespace AstroPlanner.Domain
{
    public class UserRefreshToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public ulong UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedByIp { get; set; }
        public bool IsRevoked { get; set; } = false;
        public bool IsUsed { get; set; } = false;
        public string? ReplacedByToken { get; set; }
        public bool IsActive => !IsRevoked && !IsUsed && DateTime.UtcNow < ExpiresAt;
    }
}
