using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// StudentExamAnswer entity - stores student's answer for each question
/// For MCQ/TrueFalse: stores selected option ID
/// For Essay: stores text answer
/// Auto-calculates correctness and marks for MCQ/TrueFalse
/// </summary>
public class StudentExamAnswer : BaseEntity
{
    public int StudentExamAttemptId { get; set; }
    public int ExamQuestionId { get; set; }
    public int QuestionId { get; set; }
    
    // Answer fields
    public int? SelectedOptionId { get; set; }  // For MCQ/TrueFalse: selected QuestionOption ID
    public string? AnswerText { get; set; }     // For Essay: text answer
    
    // Grading fields
    public bool? IsCorrect { get; set; }        // Auto-calculated for MCQ/TrueFalse, null for Essay
    public decimal QuestionMark { get; set; }   // Mark assigned to this question in exam
    public decimal ObtainedMark { get; set; }    // Marks obtained (auto for MCQ/TrueFalse, manual for Essay)
    public bool IsGraded { get; set; } = false; // Whether this answer has been graded
    public string? GradingNotes { get; set; }   // Teacher notes for essay grading
    
    // Navigation
    public virtual StudentExamAttempt StudentExamAttempt { get; set; } = null!;
    public virtual ExamQuestion ExamQuestion { get; set; } = null!;
    public virtual Question Question { get; set; } = null!;
    public virtual QuestionOption? SelectedOption { get; set; }
}
