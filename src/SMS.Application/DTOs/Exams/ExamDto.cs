namespace SMS.Application.DTOs.Exams;

/// <summary>
/// DTO for exam listing
/// </summary>
public class ExamListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    /// <summary>
    /// 0 = Offline, 1 = Online
    /// </summary>
    public int ExamType { get; set; }
    public string? Description { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    /// <summary>
    /// Localized course name based on Accept-Language header
    /// </summary>
    public string CourseNameLocalized { get; set; } = string.Empty;
    public int AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsPublished { get; set; }
    public List<string> SectionNames { get; set; } = new();
    /// <summary>
    /// Localized section names based on Accept-Language header
    /// </summary>
    public List<string> SectionNamesLocalized { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}

/// <summary>
/// DTO for exam details with sections
/// </summary>
public class ExamDetailsDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    /// <summary>
    /// Localized course name based on Accept-Language header
    /// </summary>
    public string CourseNameLocalized { get; set; } = string.Empty;
    public int AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    /// <summary>
    /// 0 = Offline, 1 = Online
    /// </summary>
    public int ExamType { get; set; }
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsPublished { get; set; }
    public List<int> SectionIds { get; set; } = new();
    public List<ExamSectionDto> Sections { get; set; } = new();
    public List<int> LessonIds { get; set; } = new();
    public List<ExamLessonDto> Lessons { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
}

/// <summary>
/// DTO for creating or updating an exam
/// </summary>
public class ExamUpsertDto
{
    public int CourseId { get; set; }
    public int AcademicYearId { get; set; }
    public int SemesterId { get; set; }
    public string Title { get; set; } = string.Empty;
    /// <summary>
    /// 0 = Offline, 1 = Online
    /// </summary>
    public int ExamType { get; set; } = 0;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<int> SectionIds { get; set; } = new();
    public List<int> LessonIds { get; set; } = new();
}

/// <summary>
/// DTO for exam section information
/// </summary>
public class ExamSectionDto
{
    public int SectionId { get; set; }
    public string SectionNameAr { get; set; } = string.Empty;
    public string? SectionNameEn { get; set; }
    /// <summary>
    /// Localized section name based on Accept-Language header
    /// </summary>
    public string SectionName { get; set; } = string.Empty;
    public int GradeId { get; set; }
    public string GradeNameAr { get; set; } = string.Empty;
    public string? GradeNameEn { get; set; }
    /// <summary>
    /// Localized grade name based on Accept-Language header
    /// </summary>
    public string GradeName { get; set; } = string.Empty;
}

/// <summary>
/// DTO for exam lesson information
/// </summary>
public class ExamLessonDto
{
    public int LessonId { get; set; }
    public string LessonNameAr { get; set; } = string.Empty;
    public string? LessonNameEn { get; set; }
    /// <summary>
    /// Localized lesson name based on Accept-Language header
    /// </summary>
    public string LessonName { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitNameAr { get; set; } = string.Empty;
    public string? UnitNameEn { get; set; }
    /// <summary>
    /// Localized unit name based on Accept-Language header
    /// </summary>
    public string UnitName { get; set; } = string.Empty;
    public int Order { get; set; }
}

/// <summary>
/// DTO for section lookup
/// </summary>
public class SectionLookupDto
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public int GradeId { get; set; }
    public string GradeNameAr { get; set; } = string.Empty;
    public string? GradeNameEn { get; set; }
    /// <summary>
    /// Localized grade name based on Accept-Language header (GradeNameEn if English, GradeNameAr otherwise)
    /// </summary>
    public string GradeName { get; set; } = string.Empty;
}

/// <summary>
/// DTO for exam query filters
/// </summary>
public class ExamQueryParams
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; } = "StartDate";
    public string? SortOrder { get; set; } = "desc";
    public int? CourseId { get; set; }
    public int? GradeId { get; set; }
    public int? SectionId { get; set; }
    public int? AcademicYearId { get; set; }
    public int? SemesterId { get; set; }
    public bool? IsPublished { get; set; }
}

// Keep existing exam result DTOs
public class ExamResultDto
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public string? Grade { get; set; }
    public string? Notes { get; set; }
    public DateTime? RecordedAt { get; set; }
}

public class CreateExamResultDto
{
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public decimal Score { get; set; }
    public string? Notes { get; set; }
}
