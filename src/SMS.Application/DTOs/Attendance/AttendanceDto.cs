using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Attendance;

public class AttendanceHeaderDto
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
    public string? SemesterName { get; set; }
    public DateTime AttendanceDate { get; set; }
    public int? TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public string? Notes { get; set; }
    public List<AttendanceDetailDto> Details { get; set; } = new();
}

public class AttendanceDetailDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }
}

public class CreateAttendanceDto
{
    public int ClassId { get; set; }
    public int SemesterId { get; set; }
    public DateTime AttendanceDate { get; set; }
    public int? TeacherId { get; set; }
    public string? Notes { get; set; }
    public List<CreateAttendanceDetailDto> Details { get; set; } = new();
}

public class CreateAttendanceDetailDto
{
    public int StudentId { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }
}

public class StudentAttendanceStatisticsDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public int AbsentCount { get; set; }
    public int LateCount { get; set; }
    public int PresentCount { get; set; }
    public int ExcusedCount { get; set; }
    public int TotalDays { get; set; }
}


