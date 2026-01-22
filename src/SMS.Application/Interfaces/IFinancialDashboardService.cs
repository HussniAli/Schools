using SMS.Application.DTOs.FinancialDashboard;

namespace SMS.Application.Interfaces;

/// <summary>
/// Financial dashboard service interface
/// </summary>
public interface IFinancialDashboardService
{
    /// <summary>
    /// Get financial dashboard data for a specific academic year
    /// </summary>
    Task<FinancialDashboardDto?> GetDashboardDataAsync(int academicYearId, CancellationToken cancellationToken = default);
}
