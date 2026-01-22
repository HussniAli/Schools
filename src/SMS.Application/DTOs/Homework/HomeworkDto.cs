using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Homework;

public class HomeworkDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public DateTime DueDate { get; set; }
    public int MaxScore { get; set; }
    public string? AttachmentUrl { get; set; }
    public int TotalSubmissions { get; set; }
}

public class CreateHomeworkDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SubjectId { get; set; }
    public int ClassId { get; set; }
    public int TeacherId { get; set; }
    public DateTime DueDate { get; set; }
    public int MaxScore { get; set; } = 100;
}

public class HomeworkSubmissionDto
{
    public int Id { get; set; }
    public int HomeworkId { get; set; }
    public string HomeworkTitle { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public string? SubmissionText { get; set; }
    public string? AttachmentUrl { get; set; }
    public HomeworkStatus Status { get; set; }
    public decimal? Score { get; set; }
    public string? Feedback { get; set; }
    public DateTime? GradedAt { get; set; }
}

public class SubmitHomeworkDto
{
    public int HomeworkId { get; set; }
    public string? SubmissionText { get; set; }
    public string? AttachmentUrl { get; set; }
}

public class GradeHomeworkDto
{
    public int SubmissionId { get; set; }
    public decimal Score { get; set; }
    public string? Feedback { get; set; }
}


