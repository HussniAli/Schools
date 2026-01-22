using System.ComponentModel.DataAnnotations;

namespace SMS.Application.DTOs.AdminUsers;

public class AdminUserDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Admin user list item DTO (for paginated lists)
/// </summary>
public class AdminUserListItemDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Complete admin user details DTO
/// </summary>
public class AdminUserDetailsDto
{
    public string Id { get; set; } = string.Empty;
    
    // Personal Information
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    
    // User account
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfilePicture { get; set; }
    public string PreferredLanguage { get; set; } = "en";
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
}

/// <summary>
/// DTO for creating/updating admin user
/// </summary>
public class AdminUserUpsertDto
{
    public string? Id { get; set; }
    
    // Personal Information
    [Required(ErrorMessage = "الاسم الأول مطلوب")]
    public string FirstName { get; set; } = string.Empty;
    
    public string? MiddleName { get; set; }
    
    [Required(ErrorMessage = "اسم العائلة مطلوب")]
    public string LastName { get; set; } = string.Empty;
    
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    
    // User account
    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
    public string Email { get; set; } = string.Empty;
    
    public string? PhoneNumber { get; set; }
    
    // Password (required only for new users)
    public string? Password { get; set; }
    
    public string PreferredLanguage { get; set; } = "en";
}
