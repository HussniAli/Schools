using SMS.Application.DTOs.Lessons;

namespace SMS.Application.DTOs.Units;

/// <summary>
/// Unit DTO for list/details view
/// </summary>
public class UnitDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int Order { get; set; }
    public bool IsActive { get; set; }
    public List<LessonDto> Lessons { get; set; } = new();
}

/// <summary>
/// Unit DTO for create/update
/// </summary>
public class CreateUnitDto
{
    public int CourseId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Unit DTO for update
/// </summary>
public class UpdateUnitDto : CreateUnitDto
{
    public int Id { get; set; }
}

/// <summary>
/// Unit Upsert DTO (for add-edit endpoint)
/// </summary>
public class UnitUpsertDto
{
    public int? Id { get; set; }
    public int CourseId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
}