using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Teacher assignment to class and subject
/// </summary>
public class TeacherAssignment : BaseEntity
{
    public int TeacherId { get; set; }
    public int SectionId { get; set; }
    public int SubjectId { get; set; }
    public string? AcademicYear { get; set; } // e.g., "2024-2025"
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual Teacher Teacher { get; set; } = null!;
    public virtual Section Section { get; set; } = null!;
    public virtual Subject Subject { get; set; } = null!;
}


