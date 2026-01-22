namespace SMS.Domain.Enums;

/// <summary>
/// Fee plan installment status
/// </summary>
public enum FeePlanStatus
{
    PENDING = 1,    // معلق
    PAID = 2,       // مدفوع
    OVERDUE = 3     // متأخر
}
