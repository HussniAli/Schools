using System.ComponentModel.DataAnnotations;
using SMS.Application.DTOs.Units;
using SMS.Domain.Entities;

namespace SMS.Application.DTOs.Courses;

/// <summary>
/// Course DTO for list view
/// </summary>
public class CourseListDto
{
    public int Id { get; set; }
    public int EducationalStageId { get; set; }
    public string EducationalStageName { get; set; } = string.Empty;
    /// <summary>
    /// Localized educational stage name based on Accept-Language header
    /// </summary>
    public string EducationalStageNameLocalized { get; set; } = string.Empty;
    public int GradeId { get; set; }
    public string GradeName { get; set; } = string.Empty;
    /// <summary>
    /// Localized grade name based on Accept-Language header
    /// </summary>
    public string GradeNameLocalized { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    /// <summary>
    /// Localized subject name based on Accept-Language header
    /// </summary>
    public string SubjectNameLocalized { get; set; } = string.Empty;
    public string BookNameAr { get; set; } = string.Empty;
    public string BookNameEn { get; set; } = string.Empty;
    /// <summary>
    /// Localized book name based on Accept-Language header
    /// </summary>
    public string BookNameLocalized { get; set; } = string.Empty;
    public EvaluationSystem EvaluationSystem { get; set; }
    public string EvaluationSystemName { get; set; } = string.Empty;
    /// <summary>
    /// Localized evaluation system name based on Accept-Language header
    /// </summary>
    public string EvaluationSystemNameLocalized { get; set; } = string.Empty;
    public BehavioralObjectives BehavioralObjectives { get; set; }
    public string BehavioralObjectivesName { get; set; } = string.Empty;
    /// <summary>
    /// Localized behavioral objectives name based on Accept-Language header
    /// </summary>
    public string BehavioralObjectivesNameLocalized { get; set; } = string.Empty;
    public int NumberOfSemesters { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Course DTO for create/update
/// </summary>
public class CreateCourseDto
{
    [Required(ErrorMessage = "Educational Stage is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Educational Stage must be greater than 0")]
    public int EducationalStageId { get; set; }

    [Required(ErrorMessage = "Grade is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Grade must be greater than 0")]
    public int GradeId { get; set; }

    [Required(ErrorMessage = "Subject is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Subject must be greater than 0")]
    public int SubjectId { get; set; }

    [Required(ErrorMessage = "Book Name (Arabic) is required")]
    [MaxLength(200, ErrorMessage = "Book Name (Arabic) cannot exceed 200 characters")]
    public string BookNameAr { get; set; } = string.Empty;

    [Required(ErrorMessage = "Book Name (English) is required")]
    [MaxLength(200, ErrorMessage = "Book Name (English) cannot exceed 200 characters")]
    public string BookNameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Evaluation System is required")]
    public EvaluationSystem EvaluationSystem { get; set; }

    [Required(ErrorMessage = "Behavioral Objectives is required")]
    public BehavioralObjectives BehavioralObjectives { get; set; }

    [Required(ErrorMessage = "Number of Semesters is required")]
    [Range(1, 4, ErrorMessage = "Number of Semesters must be between 1 and 4")]
    public int NumberOfSemesters { get; set; }

    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Course DTO for update
/// </summary>
public class UpdateCourseDto : CreateCourseDto
{
    [Required(ErrorMessage = "Id is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0")]
    public int Id { get; set; }
}

/// <summary>
/// Course lookup DTO (for dropdowns)
/// </summary>
public class CourseLookupDto
{
    public int Id { get; set; }
    public string BookNameAr { get; set; } = string.Empty;
    public string BookNameEn { get; set; } = string.Empty;
    /// <summary>
    /// Localized book name based on Accept-Language header (BookNameEn if English, BookNameAr otherwise)
    /// </summary>
    public string BookName { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
}

/// <summary>
/// Course Details DTO with Units and Lessons
/// </summary>
public class CourseDetailsDto : CourseListDto
{
    public List<UnitDto> Units { get; set; } = new();
}
