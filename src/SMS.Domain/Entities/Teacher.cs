using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Teacher entity linked to ApplicationUser
/// </summary>
public class Teacher : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public DateTime? HireDate { get; set; }
    public string? Qualifications { get; set; }
    
    // Navigation
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new List<TeacherAssignment>();
}


