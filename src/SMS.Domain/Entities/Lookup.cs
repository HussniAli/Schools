using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Lookup table for Gender, Nationality, Religion, etc.
/// </summary>
public class Lookup : BaseEntity
{
    public string Type { get; set; } = string.Empty; // Gender, Nationality, Religion, StudentResidence
    public string Code { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
