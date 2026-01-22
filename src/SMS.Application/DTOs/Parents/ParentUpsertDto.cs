using System.ComponentModel.DataAnnotations;

namespace SMS.Application.DTOs.Parents;

/// <summary>
/// DTO for creating/updating parent
/// </summary>
public class ParentUpsertDto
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
    
    [Required(ErrorMessage = "الرقم الوطني مطلوب")]
    public string NationalId { get; set; } = string.Empty;
    
    // Address (simplified)
    public string? Address { get; set; }
    
    // User account (for new parents)
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    
    // Students to associate with this parent
    public List<int>? StudentIds { get; set; }
}
