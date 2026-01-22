using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Junction table for many-to-many relationship between Parent and Student
/// </summary>
public class ParentStudent : BaseEntity
{
    public int ParentId { get; set; }
    public int StudentId { get; set; }
    
    // Relationship type (Father, Mother, Guardian, etc.)
    public string? RelationshipType { get; set; }
    
    // Is primary contact (for notifications, etc.)
    public bool IsPrimaryContact { get; set; } = false;
    
    // Navigation
    public virtual Parent Parent { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}
