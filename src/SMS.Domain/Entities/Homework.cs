using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Homework assignment
/// </summary>
public class Homework : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SubjectId { get; set; }
    public int SectionId { get; set; }
    public int TeacherId { get; set; }
    public DateTime AssignedDate { get; set; }
    public DateTime DueDate { get; set; }
    public int MaxScore { get; set; } = 100;
    public string? AttachmentUrl { get; set; }
    
    // Navigation
    public virtual Subject Subject { get; set; } = null!;
    public virtual Section Section { get; set; } = null!;
    public virtual Teacher Teacher { get; set; } = null!;
    public virtual ICollection<HomeworkSubmission> Submissions { get; set; } = new List<HomeworkSubmission>();
}


