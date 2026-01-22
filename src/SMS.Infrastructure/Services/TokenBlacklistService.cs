using Microsoft.Extensions.Caching.Memory;
using SMS.Application.Interfaces;

namespace SMS.Infrastructure.Services;

/// <summary>
/// In-memory token blacklist service
/// For production, consider using Redis for distributed caching
/// </summary>
public class TokenBlacklistService : ITokenBlacklistService
{
    private readonly IMemoryCache _cache;
    private const string BlacklistPrefix = "blacklist:";

    public TokenBlacklistService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task BlacklistTokenAsync(string token, DateTime expiresAt, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"{BlacklistPrefix}{token}";
        var expirationTime = expiresAt - DateTime.UtcNow;

        // Only cache if not already expired
        if (expirationTime > TimeSpan.Zero)
        {
            _cache.Set(cacheKey, true, new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = expiresAt
            });
        }

        return Task.CompletedTask;
    }

    public Task<bool> IsTokenBlacklistedAsync(string token, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"{BlacklistPrefix}{token}";
        var isBlacklisted = _cache.TryGetValue(cacheKey, out _);
        return Task.FromResult(isBlacklisted);
    }

    public Task CleanupExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        // Memory cache automatically removes expired entries
        // No manual cleanup needed
        return Task.CompletedTask;
    }
}
