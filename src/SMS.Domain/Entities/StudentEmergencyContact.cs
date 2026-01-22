using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Student emergency contact information (1:1 with Student)
/// Also known as EmergencyContact
/// </summary>
public class StudentEmergencyContact : BaseEntity
{
    public int StudentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Relation { get; set; } = string.Empty; // Father, Mother, Guardian, etc.
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    
    // Navigation
    public virtual Student Student { get; set; } = null!;
}
