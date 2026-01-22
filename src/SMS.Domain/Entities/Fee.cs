using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Fee Type enum
/// </summary>
public enum FeeType
{
    Registration = 1,      // رسوم التسجيل
    Monthly = 2,           // رسوم شهرية
    Annual = 3,            // رسوم سنوية
    Exam = 4,              // رسوم امتحانات
    Activity = 5,          // رسوم نشاطات
    Transportation = 6,    // رسوم نقل
    Other = 7              // أخرى
}

/// <summary>
/// Fee entity for school fees management
/// </summary>
public class Fee : BaseEntity
{
    public string NameAr { get; set; } = string.Empty;           // اسم الرسوم بالعربي
    public string NameEn { get; set; } = string.Empty;           // اسم الرسوم بالانجليزي
    public decimal Amount { get; set; }                          // المبلغ
    public FeeType FeeType { get; set; }                        // نوع الرسوم
    public bool IsActive { get; set; } = true;
}
