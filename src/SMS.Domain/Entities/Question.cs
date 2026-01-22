using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Question Type enumeration
/// </summary>
public enum QuestionType
{
    MCQ = 1,           // Multiple Choice Question
    TrueFalse = 2,     // True/False Question
    Essay = 3          // Essay Question (requires manual grading)
}

/// <summary>
/// Difficulty Level enumeration
/// </summary>
public enum DifficultyLevel
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}

/// <summary>
/// Question entity - belongs to a Lesson
/// Questions can be reused across multiple Exams
/// </summary>
public class Question : BaseEntity
{
    public int LessonId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionType QuestionType { get; set; }
    public decimal DefaultMark { get; set; }
    public DifficultyLevel DifficultyLevel { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual Lesson Lesson { get; set; } = null!;
    public virtual ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
    public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
    public virtual ICollection<StudentExamAnswer> StudentExamAnswers { get; set; } = new List<StudentExamAnswer>();
}
