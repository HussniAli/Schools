namespace SMS.Application.DTOs.Questions;

/// <summary>
/// Question Type enumeration (matches domain enum)
/// </summary>
public enum QuestionTypeDto
{
    MCQ = 1,
    TrueFalse = 2,
    Essay = 3
}

/// <summary>
/// Difficulty Level enumeration (matches domain enum)
/// </summary>
public enum DifficultyLevelDto
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}

/// <summary>
/// DTO for question listing
/// </summary>
public class QuestionListItemDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string LessonName { get; set; } = string.Empty;
    public string LessonNameLocalized { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public QuestionTypeDto QuestionType { get; set; }
    public string QuestionTypeName { get; set; } = string.Empty;
    public decimal DefaultMark { get; set; }
    public DifficultyLevelDto DifficultyLevel { get; set; }
    public string DifficultyLevelName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int OptionsCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}

/// <summary>
/// DTO for question details with options
/// </summary>
public class QuestionDetailsDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string LessonName { get; set; } = string.Empty;
    public string LessonNameLocalized { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string UnitNameLocalized { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string CourseNameLocalized { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public QuestionTypeDto QuestionType { get; set; }
    public string QuestionTypeName { get; set; } = string.Empty;
    public decimal DefaultMark { get; set; }
    public DifficultyLevelDto DifficultyLevel { get; set; }
    public string DifficultyLevelName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<QuestionOptionDto> Options { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
}

/// <summary>
/// DTO for creating or updating a question
/// </summary>
public class QuestionUpsertDto
{
    public int LessonId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionTypeDto QuestionType { get; set; }
    public decimal DefaultMark { get; set; }
    public DifficultyLevelDto DifficultyLevel { get; set; }
    public bool IsActive { get; set; } = true;
    public List<QuestionOptionUpsertDto> Options { get; set; } = new();
}

/// <summary>
/// DTO for question option
/// </summary>
public class QuestionOptionDto
{
    public int Id { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsCorrect { get; set; }
}

/// <summary>
/// DTO for creating or updating question option
/// </summary>
public class QuestionOptionUpsertDto
{
    public int? Id { get; set; } // Null for new options
    public string OptionText { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsCorrect { get; set; }
}

/// <summary>
/// DTO for question query parameters
/// </summary>
public class QuestionQueryParams
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; } = "CreatedAt";
    public string? SortOrder { get; set; } = "desc";
    public int? LessonId { get; set; }
    public int? UnitId { get; set; }
    public int? CourseId { get; set; }
    public QuestionTypeDto? QuestionType { get; set; }
    public DifficultyLevelDto? DifficultyLevel { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for lesson lookup (for question management)
/// </summary>
public class LessonLookupDto
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string Name { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitNameAr { get; set; } = string.Empty;
    public string? UnitNameEn { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseNameAr { get; set; } = string.Empty;
    public string? CourseNameEn { get; set; }
    public string CourseName { get; set; } = string.Empty;
}
