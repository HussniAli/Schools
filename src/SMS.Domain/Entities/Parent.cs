using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Parent entity linked to ApplicationUser
/// </summary>
public class Parent : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string ParentNumber { get; set; } = string.Empty;
    
    // Personal Information
    public string FirstName { get; set; } = string.Empty;
    public string? SecondName { get; set; }
    public string? ThirdName { get; set; }
    public string? FourthName { get; set; }
    public int? GenderId { get; set; }
    public int? NationalityId { get; set; }
    public string NationalId { get; set; } = string.Empty; // Required, unique
    
    // Address (simplified)
    public string? Address { get; set; }
    
    // Photo
    public string? PhotoUrl { get; set; }
    
    // Full name index for search (normalized)
    public string? FullNameIndex { get; set; }
    
    // Navigation
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual Lookup? Gender { get; set; }
    public virtual Lookup? Nationality { get; set; }
    public virtual ICollection<ParentStudent> ParentStudents { get; set; } = new List<ParentStudent>();
}
