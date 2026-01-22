using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// ExamQuestion junction entity - links Exam to Question
/// Allows custom marks per question in each exam
/// Questions can be reused across multiple exams with different marks
/// </summary>
public class ExamQuestion : BaseEntity
{
    public int ExamId { get; set; }
    public int QuestionId { get; set; }
    public decimal QuestionMark { get; set; }  // Custom mark for this question in this exam
    public int QuestionOrder { get; set; }     // Order of question in exam
    public bool IsRequired { get; set; } = true;
    
    // Navigation
    public virtual Exam Exam { get; set; } = null!;
    public virtual Question Question { get; set; } = null!;
    public virtual ICollection<StudentExamAnswer> StudentExamAnswers { get; set; } = new List<StudentExamAnswer>();
}
