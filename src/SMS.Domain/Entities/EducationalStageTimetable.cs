using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Timetable entries for an educational stage
/// </summary>
public class EducationalStageTimetable : BaseEntity
{
    public int EducationalStageId { get; set; }
    public byte DayOfWeek { get; set; } // 0=Sunday, 1=Monday, ..., 4=Thursday
    public int PeriodNo { get; set; } // 1, 2, 3, ...
    public TimeOnly FromTime { get; set; }
    public TimeOnly ToTime { get; set; }

    // Navigation
    public virtual EducationalStage EducationalStage { get; set; } = null!;
}
