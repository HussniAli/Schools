using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Grade/Level (e.g., Grade 1, Grade 2, etc.)
/// </summary>
public class Grade : BaseEntity
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public int Level { get; set; } // Numeric level for ordering
    public int SchoolId { get; set; }
    public int? StageId { get; set; } // Educational Stage ID
    public int SortOrder { get; set; } // Sort order within stage
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual School School { get; set; } = null!;
    public virtual EducationalStage? Stage { get; set; }
    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();
}


