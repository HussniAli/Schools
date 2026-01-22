using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Working days for an educational stage (0=Sunday, 1=Monday, ..., 4=Thursday)
/// </summary>
public class EducationalStageWorkingDay : BaseEntity
{
    public int EducationalStageId { get; set; }
    public byte DayOfWeek { get; set; } // 0=Sunday, 1=Monday, 2=Tuesday, 3=Wednesday, 4=Thursday

    // Navigation
    public virtual EducationalStage EducationalStage { get; set; } = null!;
}
