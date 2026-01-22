namespace SMS.Application.DTOs.Students;

/// <summary>
/// Complete student details DTO
/// </summary>
public class StudentDetailsDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    
    // Personal Information
    public string FirstName { get; set; } = string.Empty;
    public string? SecondName { get; set; }
    public string? ThirdName { get; set; }
    public string? FourthName { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int? GenderId { get; set; }
    public string? GenderNameAr { get; set; }
    public string? GenderNameEn { get; set; }
    public int? NationalityId { get; set; }
    public string? NationalityNameAr { get; set; }
    public string? NationalityNameEn { get; set; }
    public int? ReligionId { get; set; }
    public string? ReligionNameAr { get; set; }
    public string? ReligionNameEn { get; set; }
    public string NationalId { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public string? IdNumber { get; set; }
    public DateTime? IdIssueDate { get; set; }
    public DateTime? IdExpireDate { get; set; }
    public string? IdIssuePlace { get; set; }
    
    // Address
    public string? District { get; set; }
    public string? Street { get; set; }
    public string? Building { get; set; }
    public string? Apartment { get; set; }
    public int? StudentResidenceId { get; set; }
    public string? StudentResidenceNameAr { get; set; }
    public string? StudentResidenceNameEn { get; set; }
    
    // Emergency Contact
    public string? EmergencyName { get; set; }
    public string? EmergencyRelation { get; set; }
    public string? EmergencyPhone { get; set; }
    public string? EmergencyAddress { get; set; }
    
    // Active Student Section (Current Enrollment)
    public StudentSectionDto? ActiveStudentSection { get; set; }
    
    // Student File (from active section - for backward compatibility)
    public int? SchoolId { get; set; }
    public string? SchoolName { get; set; } = string.Empty;
    public int? AcademicYearId { get; set; }
    public string? AcademicYearName { get; set; }
    public int? SemesterId { get; set; }
    public string? SemesterName { get; set; }
    public int? StageId { get; set; }
    public string? StageNameAr { get; set; }
    public string? StageNameEn { get; set; }
    public int? GradeId { get; set; }
    public string? GradeNameAr { get; set; }
    public string? GradeNameEn { get; set; }
    public int? SectionId { get; set; }
    public string? SectionNameAr { get; set; }
    public string? SectionNameEn { get; set; }
    public string? SeatNumber { get; set; }
    public DateTime? EnrollmentDate { get; set; }
    
    // All Student Sections (enrollment history)
    public List<StudentSectionDto>? StudentSections { get; set; }
    
    // Photo
    public string? PhotoUrl { get; set; }
    
    // User info
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
}
