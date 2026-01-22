using SMS.Domain.Common;
using SMS.Domain.Enums;

namespace SMS.Domain.Entities;

/// <summary>
/// Attendance detail for a specific student
/// </summary>
public class AttendanceDetail : BaseEntity
{
    public int AttendanceHeaderId { get; set; }
    public int StudentId { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }
    
    // Navigation
    public virtual AttendanceHeader AttendanceHeader { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}


