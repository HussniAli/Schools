namespace SMS.Application.DTOs.AcademicStructure;

public class AcademicStructureTreeDto
{
    public List<StageTreeItemDto> Stages { get; set; } = new();
}

public class StageTreeItemDto
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public List<GradeTreeItemDto> Grades { get; set; } = new();
}

public class GradeTreeItemDto
{
    public int Id { get; set; }
    public int StageId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public List<SectionTreeItemDto> Sections { get; set; } = new();
}

public class SectionTreeItemDto
{
    public int Id { get; set; }
    public int GradeId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
