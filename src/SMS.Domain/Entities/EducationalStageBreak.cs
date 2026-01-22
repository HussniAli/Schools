using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Break periods for an educational stage
/// </summary>
public class EducationalStageBreak : BaseEntity
{
    public int EducationalStageId { get; set; }
    public int BreakNo { get; set; } // 1, 2, or 3
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int DurationMinutes { get; set; }

    // Navigation
    public virtual EducationalStage EducationalStage { get; set; } = null!;
}
