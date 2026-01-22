using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Question Option entity - for MCQ and True/False questions
/// Each option has an IsCorrect flag to identify the correct answer
/// </summary>
public class QuestionOption : BaseEntity
{
    public int QuestionId { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsCorrect { get; set; }
    
    // Navigation
    public virtual Question Question { get; set; } = null!;
}
