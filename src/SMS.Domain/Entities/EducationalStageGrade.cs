using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Grade numbers (1-12) associated with an educational stage
/// </summary>
public class EducationalStageGrade : BaseEntity
{
    public int EducationalStageId { get; set; }
    public int GradeNumber { get; set; } // 1-12

    // Navigation
    public virtual EducationalStage EducationalStage { get; set; } = null!;
}
