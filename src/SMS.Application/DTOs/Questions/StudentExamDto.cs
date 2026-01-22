namespace SMS.Application.DTOs.Questions;

/// <summary>
/// Exam Status enumeration (matches domain enum)
/// </summary>
public enum ExamStatusDto
{
    Started = 1,
    Submitted = 2,
    Graded = 3
}

/// <summary>
/// DTO for student exam attempt
/// </summary>
public class StudentExamAttemptDto
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? GradedAt { get; set; }
    public ExamStatusDto Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public decimal TotalMark { get; set; }
    public decimal ObtainedMark { get; set; }
    public decimal Percentage { get; set; }
    public string? GradedBy { get; set; }
    public string? Notes { get; set; }
    public List<StudentExamAnswerDto> Answers { get; set; } = new();
}

/// <summary>
/// DTO for student exam answer
/// </summary>
public class StudentExamAnswerDto
{
    public int Id { get; set; }
    public int StudentExamAttemptId { get; set; }
    public int ExamQuestionId { get; set; }
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionTypeDto QuestionType { get; set; }
    public string QuestionTypeName { get; set; } = string.Empty;
    public int QuestionOrder { get; set; }
    public decimal QuestionMark { get; set; }
    public bool IsRequired { get; set; }
    
    // Answer fields
    public int? SelectedOptionId { get; set; }
    public string? SelectedOptionText { get; set; }
    public string? AnswerText { get; set; }
    
    // Grading fields
    public bool? IsCorrect { get; set; }
    public decimal ObtainedMark { get; set; }
    public bool IsGraded { get; set; }
    public string? GradingNotes { get; set; }
    
    // Options for MCQ/TrueFalse
    public List<QuestionOptionDto> Options { get; set; } = new();
}

/// <summary>
/// DTO for starting an exam
/// </summary>
public class StartExamDto
{
    public int ExamId { get; set; }
}

/// <summary>
/// DTO for submitting exam answers
/// </summary>
public class SubmitExamAnswersDto
{
    public int StudentExamAttemptId { get; set; }
    public List<StudentAnswerItemDto> Answers { get; set; } = new();
}

/// <summary>
/// DTO for a single answer item
/// </summary>
public class StudentAnswerItemDto
{
    public int ExamQuestionId { get; set; }
    public int? SelectedOptionId { get; set; } // For MCQ/TrueFalse
    public string? AnswerText { get; set; }     // For Essay
}

/// <summary>
/// DTO for grading essay answer
/// </summary>
public class GradeEssayAnswerDto
{
    public int StudentExamAnswerId { get; set; }
    public decimal ObtainedMark { get; set; }
    public string? GradingNotes { get; set; }
}

/// <summary>
/// DTO for exam taking view (student perspective)
/// </summary>
public class ExamTakingDto
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalMark { get; set; }
    public int QuestionsCount { get; set; }
    public int ExamType { get; set; } // 0=Offline, 1=Online
    public List<ExamQuestionForTakingDto> Questions { get; set; } = new();
    public StudentExamAttemptDto? CurrentAttempt { get; set; }
}

/// <summary>
/// DTO for question in exam (student taking view)
/// </summary>
public class ExamQuestionForTakingDto
{
    public int ExamQuestionId { get; set; }
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionTypeDto QuestionType { get; set; }
    public string QuestionTypeName { get; set; } = string.Empty;
    public decimal QuestionMark { get; set; }
    public int QuestionOrder { get; set; }
    public bool IsRequired { get; set; }
    public List<QuestionOptionDto> Options { get; set; } = new();
    
    // Student's answer (if exists)
    public int? SelectedOptionId { get; set; }
    public string? AnswerText { get; set; }
    public bool HasAnswer { get; set; }
}

/// <summary>
/// DTO for student exam results list
/// </summary>
public class StudentExamResultListItemDto
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string CourseNameLocalized { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? GradedAt { get; set; }
    public ExamStatusDto Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public decimal TotalMark { get; set; }
    public decimal ObtainedMark { get; set; }
    public decimal Percentage { get; set; }
}
