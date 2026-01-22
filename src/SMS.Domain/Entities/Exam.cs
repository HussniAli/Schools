using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Exam entity - supports many-to-many relationship with sections
/// </summary>
public class Exam : BaseEntity
{
    public int CourseId { get; set; }
    public int AcademicYearId { get; set; }
    public int SemesterId { get; set; }
    public string Title { get; set; } = string.Empty;
    /// <summary>
    /// 0 = Offline, 1 = Online
    /// </summary>
    public int ExamType { get; set; } = 0;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsPublished { get; set; }
    
    // Navigation
    public virtual Course Course { get; set; } = null!;
    public virtual AcademicYear AcademicYear { get; set; } = null!;
    public virtual Semester Semester { get; set; } = null!;
    public virtual ICollection<ExamSection> ExamSections { get; set; } = new List<ExamSection>();
    public virtual ICollection<ExamLesson> ExamLessons { get; set; } = new List<ExamLesson>();
    public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>(); // Legacy - kept for backward compatibility
    public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
    public virtual ICollection<StudentExamAttempt> StudentExamAttempts { get; set; } = new List<StudentExamAttempt>();
}


