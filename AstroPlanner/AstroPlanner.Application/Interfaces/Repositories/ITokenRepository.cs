using AstroPlanner.Domain;

namespace AstroPlanner.Application.Interfaces.Repositories
{
    public interface ITokenRepository
    {
        Task<UserRefreshToken?> GetRefreshTokenAsync(string token, ulong userId);
        Task AddRefreshTokenAsync(UserRefreshToken token);
        Task RevokeAllTokensForUserAsync(ulong userId);
    }
}
