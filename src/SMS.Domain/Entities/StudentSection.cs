using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Student section/enrollment information (current enrollment)
/// Supports multiple enrollments over time, but typically one active enrollment
/// </summary>
public class StudentSection : BaseEntity
{
    public int StudentId { get; set; }
    
    // Enrollment Information
    public int SchoolId { get; set; }
    public int AcademicYearId { get; set; }
    public int? SemesterId { get; set; }
    public int StageId { get; set; }
    public int GradeId { get; set; }
    public int SectionId { get; set; } // ClassId
    public string? SeatNumber { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual Student Student { get; set; } = null!;
    public virtual AcademicYear AcademicYear { get; set; } = null!;
    public virtual Semester? Semester { get; set; }
    public virtual EducationalStage Stage { get; set; } = null!;
    public virtual Grade Grade { get; set; } = null!;
    public virtual Section Section { get; set; } = null!;
}
