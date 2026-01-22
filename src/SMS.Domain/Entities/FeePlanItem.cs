using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Fee plan item - represents a fee item with custom amount in a fee plan
/// </summary>
public class FeePlanItem : BaseEntity
{
    public int FeePlanId { get; set; }
    public int FeeId { get; set; }                    // Reference to Fee entity
    public decimal Amount { get; set; }                // Custom amount for this fee item

    // Navigation properties
    public virtual FeePlan FeePlan { get; set; } = null!;
    public virtual Fee Fee { get; set; } = null!;
}
