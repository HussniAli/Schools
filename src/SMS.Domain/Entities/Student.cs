using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Student entity linked to ApplicationUser
/// </summary>
public class Student : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    
    // Personal Information
    public string FirstName { get; set; } = string.Empty;
    public string? SecondName { get; set; }
    public string? ThirdName { get; set; }
    public string? FourthName { get; set; }
    public int? GenderId { get; set; }
    public int? NationalityId { get; set; }
    public int? ReligionId { get; set; }
    public string NationalId { get; set; } = string.Empty; // Required, unique
    public DateTime? BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public string? IdNumber { get; set; }
    public DateTime? IdIssueDate { get; set; }
    public DateTime? IdExpireDate { get; set; }
    public string? IdIssuePlace { get; set; }
    
    // Address
    public string? District { get; set; }
    public string? Street { get; set; }
    public string? Building { get; set; }
    public string? Apartment { get; set; }
    public int? StudentResidenceId { get; set; } // Lookup: سكن الطالب
    
    // Photo
    public string? PhotoUrl { get; set; }
    
    // Full name index for search (normalized)
    public string? FullNameIndex { get; set; }
    
    // Navigation
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual Lookup? Gender { get; set; }
    public virtual Lookup? Nationality { get; set; }
    public virtual Lookup? Religion { get; set; }
    public virtual Lookup? StudentResidence { get; set; }
    public virtual StudentEmergencyContact? EmergencyContact { get; set; }
    public virtual ICollection<StudentSection> StudentSections { get; set; } = new List<StudentSection>();
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public virtual ICollection<HomeworkSubmission> HomeworkSubmissions { get; set; } = new List<HomeworkSubmission>();
    public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>(); // Legacy
    public virtual ICollection<StudentExamAttempt> StudentExamAttempts { get; set; } = new List<StudentExamAttempt>();
    public virtual ICollection<AttendanceDetail> AttendanceDetails { get; set; } = new List<AttendanceDetail>();
    public virtual ICollection<ParentStudent> ParentStudents { get; set; } = new List<ParentStudent>();
}


