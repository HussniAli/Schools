using System.ComponentModel.DataAnnotations;

namespace SMS.Application.DTOs.Students;

/// <summary>
/// Student section/enrollment DTO
/// </summary>
public class StudentSectionDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SchoolId { get; set; }
    public string? SchoolName { get; set; }
    public int AcademicYearId { get; set; }
    public string? AcademicYearName { get; set; }
    public int? SemesterId { get; set; }
    public string? SemesterName { get; set; }
    public int StageId { get; set; }
    public string? StageNameAr { get; set; }
    public string? StageNameEn { get; set; }
    public int GradeId { get; set; }
    public string? GradeNameAr { get; set; }
    public string? GradeNameEn { get; set; }
    public int SectionId { get; set; }
    public string? SectionNameAr { get; set; }
    public string? SectionNameEn { get; set; }
    public string? SeatNumber { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for creating/updating student section
/// </summary>
public class StudentSectionUpsertDto
{
    public int? Id { get; set; }
    public int StudentId { get; set; }
    
    [Required(ErrorMessage = "المدرسة مطلوبة")]
    public int SchoolId { get; set; }
    
    [Required(ErrorMessage = "السنة الدراسية مطلوبة")]
    public int AcademicYearId { get; set; }
    
    public int? SemesterId { get; set; }
    
    [Required(ErrorMessage = "المرحلة مطلوبة")]
    public int StageId { get; set; }
    
    [Required(ErrorMessage = "الصف مطلوب")]
    public int GradeId { get; set; }
    
    [Required(ErrorMessage = "الشعبة مطلوبة")]
    public int SectionId { get; set; }
    
    public string? SeatNumber { get; set; }
    
    [Required(ErrorMessage = "تاريخ الالتحاق مطلوب")]
    public DateTime EnrollmentDate { get; set; }
    
    public bool IsActive { get; set; } = true;
}
