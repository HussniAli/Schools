namespace SMS.Application.DTOs.Lessons;

/// <summary>
/// Lesson DTO for list/details view
/// </summary>
public class LessonDto
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int Order { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Lesson DTO for create/update
/// </summary>
public class CreateLessonDto
{
    public int UnitId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Lesson DTO for update
/// </summary>
public class UpdateLessonDto : CreateLessonDto
{
    public int Id { get; set; }
}

/// <summary>
/// Lesson Upsert DTO (for add-edit endpoint)
/// </summary>
public class LessonUpsertDto
{
    public int? Id { get; set; }
    public int UnitId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
}