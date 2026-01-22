using SMS.Domain.Common;
using SMS.Domain.Enums;

namespace SMS.Domain.Entities;

/// <summary>
/// Fee plan installment - represents a single payment installment
/// </summary>
public class FeePlanInstallment : BaseEntity
{
    public int FeePlanId { get; set; }
    public int Number { get; set; }                    // Installment number (1, 2, 3, ...)
    public DateTime DueDate { get; set; }              // Due date for this installment
    public decimal Amount { get; set; }                // Amount for this installment
    public FeePlanStatus Status { get; set; } = FeePlanStatus.PENDING;

    // Navigation properties
    public virtual FeePlan FeePlan { get; set; } = null!;
}
