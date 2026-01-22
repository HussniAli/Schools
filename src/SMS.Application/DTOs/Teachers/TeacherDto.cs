using System.ComponentModel.DataAnnotations;

namespace SMS.Application.DTOs.Teachers;

public class TeacherDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public DateTime? HireDate { get; set; }
}

/// <summary>
/// Teacher list item DTO (for paginated lists)
/// </summary>
public class TeacherListItemDto
{
    public int Id { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Specialization { get; set; }
    public DateTime? HireDate { get; set; }
    public string? Qualifications { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Complete teacher details DTO
/// </summary>
public class TeacherDetailsDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    
    // Personal Information
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    
    // Professional Information
    public string? Specialization { get; set; }
    public DateTime? HireDate { get; set; }
    public string? Qualifications { get; set; }
    
    // User info
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? ProfilePicture { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
}

/// <summary>
/// DTO for creating/updating teacher
/// </summary>
public class TeacherUpsertDto
{
    public int? Id { get; set; }
    
    // Personal Information
    [Required(ErrorMessage = "الاسم الأول مطلوب")]
    public string FirstName { get; set; } = string.Empty;
    
    public string? MiddleName { get; set; }
    
    [Required(ErrorMessage = "اسم العائلة مطلوب")]
    public string LastName { get; set; } = string.Empty;
    
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    
    // Professional Information
    [Required(ErrorMessage = "رقم الموظف مطلوب")]
    public string EmployeeNumber { get; set; } = string.Empty;
    
    public string? Specialization { get; set; }
    public DateTime? HireDate { get; set; }
    public string? Qualifications { get; set; }
    
    // User account
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}

public class TeacherLookupDto
{
    public int Id { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}

public class TeacherAssignmentDto
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string? AcademicYear { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTeacherAssignmentDto
{
    public int TeacherId { get; set; }
    public int ClassId { get; set; }
    public int SubjectId { get; set; }
    public string? AcademicYear { get; set; }
}


