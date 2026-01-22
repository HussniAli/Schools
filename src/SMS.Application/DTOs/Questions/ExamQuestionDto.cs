namespace SMS.Application.DTOs.Questions;

/// <summary>
/// DTO for exam question (question within an exam)
/// </summary>
public class ExamQuestionDto
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionTypeDto QuestionType { get; set; }
    public string QuestionTypeName { get; set; } = string.Empty;
    public decimal QuestionMark { get; set; }
    public decimal DefaultMark { get; set; }
    public int QuestionOrder { get; set; }
    public bool IsRequired { get; set; }
    public DifficultyLevelDto DifficultyLevel { get; set; }
    public string DifficultyLevelName { get; set; } = string.Empty;
    public int LessonId { get; set; }
    public string LessonName { get; set; } = string.Empty;
    public string LessonNameLocalized { get; set; } = string.Empty;
    public List<QuestionOptionDto> Options { get; set; } = new();
}

/// <summary>
/// DTO for adding questions to an exam
/// </summary>
public class AddExamQuestionsDto
{
    public int ExamId { get; set; }
    public List<ExamQuestionItemDto> Questions { get; set; } = new();
}

/// <summary>
/// DTO for a single question item in exam
/// </summary>
public class ExamQuestionItemDto
{
    public int QuestionId { get; set; }
    public decimal QuestionMark { get; set; }
    public int QuestionOrder { get; set; }
    public bool IsRequired { get; set; } = true;
}

/// <summary>
/// DTO for updating exam question
/// </summary>
public class UpdateExamQuestionDto
{
    public decimal QuestionMark { get; set; }
    public int QuestionOrder { get; set; }
    public bool IsRequired { get; set; }
}

/// <summary>
/// DTO for exam questions list (for exam details)
/// </summary>
public class ExamQuestionsListDto
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public decimal TotalMark { get; set; }
    public int QuestionsCount { get; set; }
    public List<ExamQuestionDto> Questions { get; set; } = new();
}

/// <summary>
/// DTO for available questions to add to exam (filtered by course)
/// </summary>
public class AvailableQuestionDto
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionTypeDto QuestionType { get; set; }
    public string QuestionTypeName { get; set; } = string.Empty;
    public decimal DefaultMark { get; set; }
    public DifficultyLevelDto DifficultyLevel { get; set; }
    public string DifficultyLevelName { get; set; } = string.Empty;
    public int LessonId { get; set; }
    public string LessonName { get; set; } = string.Empty;
    public string LessonNameLocalized { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string UnitNameLocalized { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsAlreadyInExam { get; set; } // Whether this question is already added to the exam
    public int? ExamQuestionId { get; set; } // If already in exam, the ExamQuestion ID
}
