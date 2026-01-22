using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Attendance header for a class on a specific date
/// </summary>
public class AttendanceHeader : BaseEntity
{
    public int SectionId { get; set; }
    public int SemesterId { get; set; }
    public DateTime AttendanceDate { get; set; }
    public int? TeacherId { get; set; }
    public string? Notes { get; set; }
    
    // Navigation
    public virtual Section Section { get; set; } = null!;
    public virtual Semester Semester { get; set; } = null!;
    public virtual Teacher? Teacher { get; set; }
    public virtual ICollection<AttendanceDetail> AttendanceDetails { get; set; } = new List<AttendanceDetail>();
}


