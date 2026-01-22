namespace SMS.Application.Interfaces;

/// <summary>
/// Service for managing blacklisted JWT tokens
/// </summary>
public interface ITokenBlacklistService
{
    /// <summary>
    /// Add a token to the blacklist
    /// </summary>
    Task BlacklistTokenAsync(string token, DateTime expiresAt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if a token is blacklisted
    /// </summary>
    Task<bool> IsTokenBlacklistedAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clean up expired blacklisted tokens
    /// </summary>
    Task CleanupExpiredTokensAsync(CancellationToken cancellationToken = default);
}
