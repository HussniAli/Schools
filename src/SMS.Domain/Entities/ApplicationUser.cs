using Microsoft.AspNetCore.Identity;

namespace SMS.Domain.Entities;

/// <summary>
/// Extended Identity User with additional properties
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? ProfilePicture { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public bool IsDeleted { get; set; }
    public string PreferredLanguage { get; set; } = "en"; // en or ar
    
    // Navigation properties
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public virtual Student? Student { get; set; }
    public virtual Parent? Parent { get; set; }
    public virtual Teacher? Teacher { get; set; }
}


