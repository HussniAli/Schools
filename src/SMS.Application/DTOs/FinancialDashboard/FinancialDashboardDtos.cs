namespace SMS.Application.DTOs.FinancialDashboard;

/// <summary>
/// Financial statistics for the dashboard
/// </summary>
public class FinancialStatisticsDto
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalPendingPayments { get; set; }
    public decimal TotalCompletedPayments { get; set; }
    public decimal OutstandingBalance { get; set; }
    public int NumberOfPayments { get; set; }
    public int NumberOfPendingInstallments { get; set; }
    public decimal AveragePaymentAmount { get; set; }
    public decimal CollectionRate { get; set; }
}

/// <summary>
/// Monthly revenue breakdown
/// </summary>
public class MonthlyRevenueDto
{
    public string Month { get; set; } = string.Empty;
    public int MonthNumber { get; set; }
    public decimal Amount { get; set; }
}

/// <summary>
/// Payment method breakdown
/// </summary>
public class PaymentMethodBreakdownDto
{
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Percentage { get; set; }
}

/// <summary>
/// Fee type revenue breakdown
/// </summary>
public class FeeTypeRevenueDto
{
    public string FeeType { get; set; } = string.Empty;
    public string FeeTypeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Percentage { get; set; }
}

/// <summary>
/// Recent payment summary
/// </summary>
public class RecentPaymentSummaryDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }
}

/// <summary>
/// Main financial dashboard data
/// </summary>
public class FinancialDashboardDto
{
    public int AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public FinancialStatisticsDto Statistics { get; set; } = new();
    public List<MonthlyRevenueDto> MonthlyRevenue { get; set; } = new();
    public List<PaymentMethodBreakdownDto> PaymentMethodBreakdown { get; set; } = new();
    public List<FeeTypeRevenueDto> FeeTypeRevenue { get; set; } = new();
    public List<RecentPaymentSummaryDto> RecentPayments { get; set; } = new();
}
