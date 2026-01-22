using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Educational Stage (e.g., Elementary, Middle, High School)
/// </summary>
public class EducationalStage : BaseEntity
{
    public int AcademicYearId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int StageOrder { get; set; }
    public TimeOnly DayStart { get; set; }
    public TimeOnly DayEnd { get; set; }
    public int PeriodCount { get; set; }
    public int PeriodDurationMinutes { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public virtual AcademicYear AcademicYear { get; set; } = null!;
    public virtual ICollection<EducationalStageGrade> Grades { get; set; } = new List<EducationalStageGrade>();
    public virtual ICollection<EducationalStageWorkingDay> WorkingDays { get; set; } = new List<EducationalStageWorkingDay>();
    public virtual ICollection<EducationalStageBreak> Breaks { get; set; } = new List<EducationalStageBreak>();
    public virtual ICollection<EducationalStageTimetable> Timetable { get; set; } = new List<EducationalStageTimetable>();
}
