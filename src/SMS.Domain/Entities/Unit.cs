using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Unit entity - represents a unit within a course
/// </summary>
public class Unit : BaseEntity
{
    public int CourseId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual Course Course { get; set; } = null!;
    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}