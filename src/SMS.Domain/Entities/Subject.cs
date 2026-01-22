using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Subject Type (Scientific / Literary)
/// </summary>
public enum SubjectType
{
    Scientific = 1,  // علمية
    Literary = 2     // أدبية
}

/// <summary>
/// Subject (e.g., Math, Science, English)
/// </summary>
public class Subject : BaseEntity
{
    public string Code { get; set; } = string.Empty;              // الرقم
    public string NameAr { get; set; } = string.Empty;            // اسم المادة بالعربي
    public string NameEn { get; set; } = string.Empty;            // اسم المادة بالانجليزي
    public string ShortName { get; set; } = string.Empty;        // الاختصار بالعربي
    public SubjectType SubjectType { get; set; }                  // علمية / أدبية
    public int SubSubjectsCount { get; set; }                     // عدد المواد الفرعية
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    // Optional fields
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    
    // Navigation
    public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new List<TeacherAssignment>();
    public virtual ICollection<Homework> Homeworks { get; set; } = new List<Homework>();
    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}


