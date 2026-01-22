namespace SMS.Application.DTOs.Parents;

/// <summary>
/// Complete parent details DTO
/// </summary>
public class ParentDetailsDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string ParentNumber { get; set; } = string.Empty;
    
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
    public string NationalId { get; set; } = string.Empty;
    
    // Address (simplified)
    public string? Address { get; set; }
    
    // Photo
    public string? PhotoUrl { get; set; }
    
    // User info
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    
    // Students
    public List<ParentStudentDto>? Students { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
}
