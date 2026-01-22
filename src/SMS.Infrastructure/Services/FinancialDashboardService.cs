using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMS.Application.DTOs.FinancialDashboard;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Domain.Enums;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class FinancialDashboardService : IFinancialDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<FinancialDashboardService> _logger;

    public FinancialDashboardService(ApplicationDbContext context, ILogger<FinancialDashboardService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<FinancialDashboardDto?> GetDashboardDataAsync(int academicYearId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Verify academic year exists
            var academicYear = await _context.AcademicYears
                .FirstOrDefaultAsync(ay => ay.Id == academicYearId, cancellationToken);

            if (academicYear == null)
            {
                _logger.LogWarning("Academic year {AcademicYearId} not found", academicYearId);
                return null;
            }

            var startDate = academicYear.StartDate;
            var endDate = academicYear.EndDate;

            // Get all payments for this academic year
            var payments = await _context.Payments
                .Include(p => p.FeePlanInstallment)
                    .ThenInclude(fpi => fpi.FeePlan)
                        .ThenInclude(fp => fp.Student)
                            .ThenInclude(s => s.User)
                .Include(p => p.FeePlanInstallment)
                    .ThenInclude(fpi => fpi.FeePlan)
                        .ThenInclude(fp => fp.AcademicYear)
                .Include(p => p.FeePlanInstallment)
                    .ThenInclude(fpi => fpi.FeePlan)
                        .ThenInclude(fp => fp.FeePlanItems)
                            .ThenInclude(fpi => fpi.Fee)
                .Where(p => p.FeePlanInstallment.FeePlan.AcademicYearId == academicYearId &&
                           p.PaymentDate >= startDate &&
                           p.PaymentDate <= endDate)
                .ToListAsync(cancellationToken);

            // Get all fee plan installments for this academic year
            var installments = await _context.FeePlanInstallments
                .Include(fpi => fpi.FeePlan)
                    .ThenInclude(fp => fp.AcademicYear)
                .Where(fpi => fpi.FeePlan.AcademicYearId == academicYearId)
                .ToListAsync(cancellationToken);

            // Calculate statistics
            var totalRevenue = payments.Sum(p => p.Amount);
            var totalCompletedPayments = totalRevenue; // All payments are completed by definition
            var numberOfPayments = payments.Count;

            // Calculate pending installments (not paid or partially paid)
            var pendingInstallments = installments
                .Where(i => i.Status == FeePlanStatus.PENDING || i.Status == FeePlanStatus.OVERDUE)
                .ToList();

            var totalPendingPayments = pendingInstallments.Sum(i => i.Amount) - 
                                      payments.Where(p => pendingInstallments.Any(pi => pi.Id == p.FeePlanInstallmentId))
                                              .Sum(p => p.Amount);

            // Calculate outstanding balance (total installments - total payments)
            var totalInstallmentsAmount = installments.Sum(i => i.Amount);
            var outstandingBalance = totalInstallmentsAmount - totalRevenue;

            var numberOfPendingInstallments = pendingInstallments.Count;
            var averagePaymentAmount = numberOfPayments > 0 ? totalRevenue / numberOfPayments : 0;
            var collectionRate = totalInstallmentsAmount > 0 
                ? (totalRevenue / totalInstallmentsAmount) * 100 
                : 0;

            var statistics = new FinancialStatisticsDto
            {
                TotalRevenue = totalRevenue,
                TotalPendingPayments = totalPendingPayments > 0 ? totalPendingPayments : 0,
                TotalCompletedPayments = totalCompletedPayments,
                OutstandingBalance = outstandingBalance > 0 ? outstandingBalance : 0,
                NumberOfPayments = numberOfPayments,
                NumberOfPendingInstallments = numberOfPendingInstallments,
                AveragePaymentAmount = averagePaymentAmount,
                CollectionRate = collectionRate
            };

            // Calculate monthly revenue
            var monthlyRevenue = payments
                .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
                .Select(g => new MonthlyRevenueDto
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                    MonthNumber = g.Key.Month,
                    Amount = g.Sum(p => p.Amount)
                })
                .OrderBy(m => m.MonthNumber)
                .ToList();

            // Calculate payment method breakdown
            var paymentMethodBreakdown = payments
                .GroupBy(p => p.PaymentMethod ?? "Unknown")
                .Select(g => new PaymentMethodBreakdownDto
                {
                    PaymentMethod = g.Key,
                    Amount = g.Sum(p => p.Amount)
                })
                .ToList();

            var totalPaymentMethodAmount = paymentMethodBreakdown.Sum(p => p.Amount);
            foreach (var item in paymentMethodBreakdown)
            {
                item.Percentage = totalPaymentMethodAmount > 0 
                    ? (item.Amount / totalPaymentMethodAmount) * 100 
                    : 0;
            }

            // Calculate fee type revenue (from FeePlanItems linked to payments)
            var feeTypeRevenueData = new Dictionary<FeeType, (decimal Amount, string NameAr, string NameEn)>();

            foreach (var payment in payments)
            {
                var feePlanItems = payment.FeePlanInstallment.FeePlan.FeePlanItems;
                foreach (var feePlanItem in feePlanItems)
                {
                    var fee = feePlanItem.Fee;
                    var feeType = fee.FeeType;
                    var installmentAmount = payment.FeePlanInstallment.Amount;
                    var paymentAmountForItem = installmentAmount > 0 
                        ? payment.Amount * (feePlanItem.Amount / installmentAmount)
                        : 0;

                    if (feeTypeRevenueData.ContainsKey(feeType))
                    {
                        var existing = feeTypeRevenueData[feeType];
                        feeTypeRevenueData[feeType] = (
                            existing.Amount + paymentAmountForItem,
                            existing.NameAr,
                            existing.NameEn
                        );
                    }
                    else
                    {
                        feeTypeRevenueData[feeType] = (
                            paymentAmountForItem,
                            fee.NameAr,
                            fee.NameEn
                        );
                    }
                }
            }

            var feeTypeRevenue = feeTypeRevenueData
                .Select(kvp => new FeeTypeRevenueDto
                {
                    FeeType = kvp.Key.ToString(),
                    FeeTypeName = kvp.Value.NameEn, // Use English name by default
                    Amount = kvp.Value.Amount
                })
                .ToList();

            var totalFeeTypeAmount = feeTypeRevenue.Sum(f => f.Amount);
            foreach (var item in feeTypeRevenue)
            {
                item.Percentage = totalFeeTypeAmount > 0 
                    ? (item.Amount / totalFeeTypeAmount) * 100 
                    : 0;
            }

            // Get recent payments (last 10)
            var recentPayments = payments
                .OrderByDescending(p => p.PaymentDate)
                .Take(10)
                .Select(p => new RecentPaymentSummaryDto
                {
                    Id = p.Id,
                    StudentId = p.FeePlanInstallment.FeePlan.StudentId,
                    StudentNumber = p.FeePlanInstallment.FeePlan.Student.StudentNumber,
                    StudentName = p.FeePlanInstallment.FeePlan.Student.User.FullName,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod
                })
                .ToList();

            return new FinancialDashboardDto
            {
                AcademicYearId = academicYearId,
                AcademicYearName = academicYear.Name,
                Statistics = statistics,
                MonthlyRevenue = monthlyRevenue,
                PaymentMethodBreakdown = paymentMethodBreakdown,
                FeeTypeRevenue = feeTypeRevenue,
                RecentPayments = recentPayments
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting financial dashboard data for academic year {AcademicYearId}", academicYearId);
            throw;
        }
    }
}
