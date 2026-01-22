using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Payment entity - represents a payment made for a fee plan installment
/// </summary>
public class Payment : BaseEntity
{
    public int FeePlanInstallmentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? PaymentMethod { get; set; } // Cash, Bank Transfer, Check, etc.
    public string? ReferenceNumber { get; set; } // Receipt number, transaction ID, etc.
    public string? Notes { get; set; }

    // Navigation properties
    public virtual FeePlanInstallment FeePlanInstallment { get; set; } = null!;
}
