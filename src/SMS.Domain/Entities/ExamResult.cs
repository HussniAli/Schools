using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Exam result for a student
/// </summary>
public class ExamResult : BaseEntity
{
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public decimal Score { get; set; }
    public string? Grade { get; set; } // A, B, C, etc.
    public string? Notes { get; set; }
    public DateTime? RecordedAt { get; set; }
    
    // Navigation
    public virtual Exam Exam { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}


