namespace SMS.Application.DTOs.Sections;

public class SectionDto
{
    public int Id { get; set; }
    public int GradeId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public string? BuildingName { get; set; }
    public int FloorNumber { get; set; }
    public int Capacity { get; set; }
    public bool IsActive { get; set; }
}

public class SectionUpsertDto
{
    public int? Id { get; set; }
    public int GradeId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string? BuildingName { get; set; }
    public int FloorNumber { get; set; }
    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;
}
