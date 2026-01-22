using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Exam Status enumeration
/// </summary>
public enum ExamStatus
{
    Started = 1,      // Student started the exam
    Submitted = 2,    // Student submitted answers (awaiting grading)
    Graded = 3        // Exam has been graded (all questions evaluated)
}

/// <summary>
/// StudentExamAttempt entity - tracks student's exam attempt
/// One student can have multiple attempts per exam (if allowed)
/// </summary>
public class StudentExamAttempt : BaseEntity
{
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? GradedAt { get; set; }
    public ExamStatus Status { get; set; } = ExamStatus.Started;
    public decimal TotalMark { get; set; }      // Total marks for the exam (sum of all question marks)
    public decimal ObtainedMark { get; set; }  // Marks obtained by student
    public string? GradedBy { get; set; }      // User who graded the exam (for essay questions)
    public string? Notes { get; set; }
    
    // Navigation
    public virtual Exam Exam { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
    public virtual ICollection<StudentExamAnswer> StudentExamAnswers { get; set; } = new List<StudentExamAnswer>();
}
