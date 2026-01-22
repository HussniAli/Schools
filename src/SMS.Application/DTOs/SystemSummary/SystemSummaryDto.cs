namespace SMS.Application.DTOs.SystemSummary;

/// <summary>
/// Summary of all system modules for admin adjust system dashboard
/// </summary>
public class SystemSummaryDto
{
    /// <summary>
    /// Count of educational stages
    /// </summary>
    public int EducationalStages { get; set; }

    /// <summary>
    /// Count of schools (school data)
    /// </summary>
    public int SchoolData { get; set; }

    /// <summary>
    /// Count of academic years
    /// </summary>
    public int AcademicYears { get; set; }

    /// <summary>
    /// Count of grades
    /// </summary>
    public int Grades { get; set; }

    /// <summary>
    /// Count of sections
    /// </summary>
    public int Sections { get; set; }

    /// <summary>
    /// Count of subjects
    /// </summary>
    public int Subjects { get; set; }

    /// <summary>
    /// Count of financial years (academic years)
    /// </summary>
    public int FinancialYears { get; set; }

    /// <summary>
    /// Count of roles/permissions
    /// </summary>
    public int Permissions { get; set; }

    /// <summary>
    /// Count of courses
    /// </summary>
    public int Courses { get; set; }

    /// <summary>
    /// Count of schedules
    /// </summary>
    public int Schedules { get; set; }

    /// <summary>
    /// Count of fees
    /// </summary>
    public int Fees { get; set; }

    /// <summary>
    /// Count of evaluation criteria (lookups)
    /// </summary>
    public int EvaluationCriteria { get; set; }

    /// <summary>
    /// Count of student promotions (enrollments for current year)
    /// </summary>
    public int StudentPromotions { get; set; }
}
