using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Semester within an academic year.
/// </summary>
public class Semester : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int AcademicYearId { get; set; }
    public virtual AcademicYear AcademicYear { get; set; } = null!;
}
