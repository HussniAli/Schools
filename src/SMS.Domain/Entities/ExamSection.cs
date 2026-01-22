namespace SMS.Domain.Entities;

/// <summary>
/// Junction table for many-to-many relationship between Exam and Section
/// </summary>
public class ExamSection
{
    public int ExamId { get; set; }
    public int SectionId { get; set; }
    
    // Navigation properties
    public virtual Exam Exam { get; set; } = null!;
    public virtual Section Section { get; set; } = null!;
}
