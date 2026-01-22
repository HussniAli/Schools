using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Section (e.g., Section 1-A, Section 1-B)
/// </summary>
public class Section : BaseEntity
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public int GradeId { get; set; }
    public int? RoomNumber { get; set; }
    public int MaxCapacity { get; set; } = 30;
    public string? BuildingName { get; set; }
    public int FloorNumber { get; set; }
    
    // Navigation
    public virtual Grade Grade { get; set; } = null!;
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new List<TeacherAssignment>();
    public virtual ICollection<AttendanceHeader> AttendanceHeaders { get; set; } = new List<AttendanceHeader>();
    public virtual ICollection<ExamSection> ExamSections { get; set; } = new List<ExamSection>();
}


