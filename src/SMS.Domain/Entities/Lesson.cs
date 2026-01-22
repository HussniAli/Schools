using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Lesson entity - represents a lesson within a unit
/// </summary>
public class Lesson : BaseEntity
{
    public int UnitId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual Unit Unit { get; set; } = null!;
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    public virtual ICollection<ExamLesson> Exams { get; set; } = new List<ExamLesson>();
}