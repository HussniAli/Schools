namespace SMS.Application.DTOs.Students;

/// <summary>
/// Student list item DTO (for paginated lists)
/// </summary>
public class StudentListItemDto
{
    public int Id { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? NationalId { get; set; }
    public string? GenderNameAr { get; set; }
    public string? GenderNameEn { get; set; }
    /// <summary>
    /// Localized gender name based on Accept-Language header
    /// </summary>
    public string? GenderName { get; set; }
    public string? SchoolName { get; set; }
    /// <summary>
    /// Localized school name based on Accept-Language header
    /// </summary>
    public string? SchoolNameLocalized { get; set; }
    public string? GradeNameAr { get; set; }
    public string? GradeNameEn { get; set; }
    /// <summary>
    /// Localized grade name based on Accept-Language header
    /// </summary>
    public string? GradeName { get; set; }
    public string? SectionNameAr { get; set; }
    public string? SectionNameEn { get; set; }
    /// <summary>
    /// Localized section name based on Accept-Language header
    /// </summary>
    public string? SectionName { get; set; }
    public DateTime? EnrollmentDate { get; set; }
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; }
    public int AttendanceCount { get; set; } // Total number of attendance records for this student
}
