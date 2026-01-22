namespace SMS.Application.DTOs.Students;

/// <summary>
/// Generic lookup DTO for Gender, Nationality, Religion, etc.
/// </summary>
public class LookupDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
