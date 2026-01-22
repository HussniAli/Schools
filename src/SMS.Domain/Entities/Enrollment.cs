using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Student enrollment in a class
/// </summary>
public class Enrollment : BaseEntity
{
    public int StudentId { get; set; }
    public int SectionId { get; set; }
    public string? AcademicYear { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual Student Student { get; set; } = null!;
    public virtual Section Section { get; set; } = null!;
}


