namespace SMS.Domain.Entities;

/// <summary>
/// Junction table for many-to-many relationship between Exam and Lesson
/// </summary>
public class ExamLesson
{
    public int ExamId { get; set; }
    public int LessonId { get; set; }
    
    // Navigation properties
    public virtual Exam Exam { get; set; } = null!;
    public virtual Lesson Lesson { get; set; } = null!;
}
