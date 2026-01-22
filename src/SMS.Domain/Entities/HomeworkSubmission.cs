using SMS.Domain.Common;
using SMS.Domain.Enums;

namespace SMS.Domain.Entities;

/// <summary>
/// Student homework submission
/// </summary>
public class HomeworkSubmission : BaseEntity
{
    public int HomeworkId { get; set; }
    public int StudentId { get; set; }
    public DateTime SubmittedAt { get; set; }
    public string? SubmissionText { get; set; }
    public string? AttachmentUrl { get; set; }
    public HomeworkStatus Status { get; set; }
    public decimal? Score { get; set; }
    public string? Feedback { get; set; }
    public DateTime? GradedAt { get; set; }
    public int? GradedByTeacherId { get; set; }
    
    // Navigation
    public virtual Homework Homework { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}


