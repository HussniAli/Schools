using SMS.Application.DTOs.SystemSummary;

namespace SMS.Application.Interfaces;

/// <summary>
/// Service for getting system-wide summary statistics for admin dashboard
/// </summary>
public interface ISystemSummaryService
{
    /// <summary>
    /// Get summary counts for all system modules
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>System summary with counts for all modules</returns>
    Task<SystemSummaryDto> GetSystemSummaryAsync(CancellationToken cancellationToken = default);
}
