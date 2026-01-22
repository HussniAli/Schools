using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Student fee plan entity - represents a payment plan for a student in a specific academic year
/// </summary>
public class FeePlan : BaseEntity
{
    public int StudentId { get; set; }
    public int AcademicYearId { get; set; }
    public decimal TotalAmount { get; set; }           // Total amount before discount
    public decimal DiscountAmount { get; set; }        // Discount applied
    public decimal NetAmount { get; set; }            // Net amount after discount
    public int InstallmentsCount { get; set; }        // Number of installments
    public DateTime FirstDueDate { get; set; }         // First installment due date

    // Navigation properties
    public virtual Student Student { get; set; } = null!;
    public virtual AcademicYear AcademicYear { get; set; } = null!;
    public virtual ICollection<FeePlanItem> FeePlanItems { get; set; } = new List<FeePlanItem>();
    public virtual ICollection<FeePlanInstallment> Installments { get; set; } = new List<FeePlanInstallment>();
}
