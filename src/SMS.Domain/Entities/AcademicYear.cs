using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Academic year with related semesters.
/// </summary>
public class AcademicYear : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrentYear { get; set; }

    public virtual ICollection<Semester> Semesters { get; set; } = new List<Semester>();
}
