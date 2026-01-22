using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Evaluation System Type
/// </summary>
public enum EvaluationSystem
{
    Percentage = 1,      // نسبة مئوية
    LetterGrade = 2,     // درجات حرفية
    Points = 3           // نقاط
}

/// <summary>
/// Behavioral Objectives Type
/// </summary>
public enum BehavioralObjectives
{
    Knowledge = 1,        // المعرفة
    Understanding = 2,    // الفهم
    Application = 3,     // التطبيق
    Analysis = 4,        // التحليل
    Synthesis = 5,       // التركيب
    Evaluation = 6       // التقويم
}

/// <summary>
/// Course entity
/// </summary>
public class Course : BaseEntity
{
    public int EducationalStageId { get; set; }
    public int GradeId { get; set; }
    public int SubjectId { get; set; }
    public string BookNameAr { get; set; } = string.Empty;
    public string BookNameEn { get; set; } = string.Empty;
    public EvaluationSystem EvaluationSystem { get; set; }
    public BehavioralObjectives BehavioralObjectives { get; set; }
    public int NumberOfSemesters { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual EducationalStage EducationalStage { get; set; } = null!;
    public virtual Grade Grade { get; set; } = null!;
    public virtual Subject Subject { get; set; } = null!;
    public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();
}
