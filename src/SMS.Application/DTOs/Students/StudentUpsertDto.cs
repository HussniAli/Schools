using System.ComponentModel.DataAnnotations;

namespace SMS.Application.DTOs.Students;

/// <summary>
/// DTO for creating/updating student
/// </summary>
public class StudentUpsertDto
{
    public int? Id { get; set; }
    
    // Personal Information
    [Required(ErrorMessage = "الاسم الأول مطلوب")]
    public string FirstName { get; set; } = string.Empty;
    
    public string? SecondName { get; set; }
    public string? ThirdName { get; set; }
    public string? FourthName { get; set; }
    
    [Required(ErrorMessage = "الجنس مطلوب")]
    public int? GenderId { get; set; }
    
    [Required(ErrorMessage = "الجنسية مطلوبة")]
    public int? NationalityId { get; set; }
    
    public int? ReligionId { get; set; }
    
    [Required(ErrorMessage = "الرقم الوطني مطلوب")]
    public string NationalId { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "تاريخ الميلاد مطلوب")]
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
    
    // Emergency Contact
    [Required(ErrorMessage = "اسم جهة الاتصال في حالات الطوارئ مطلوب")]
    public string EmergencyName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "العلاقة مطلوبة")]
    public string EmergencyRelation { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    public string EmergencyPhone { get; set; } = string.Empty;
    
    public string? EmergencyAddress { get; set; }
    
    // Student Section (Enrollment) - Optional, can be set separately
    public StudentSectionUpsertDto? StudentSection { get; set; }
    
    // User account (for new students)
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}
