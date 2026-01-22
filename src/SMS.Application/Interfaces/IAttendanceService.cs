using SMS.Application.DTOs.Attendance;

namespace SMS.Application.Interfaces;

public interface IAttendanceService
{
    Task<AttendanceHeaderDto?> GetAttendanceAsync(int classId, DateTime date, CancellationToken cancellationToken = default);
    Task<List<AttendanceHeaderDto>> GetAttendanceByClassAsync(int classId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<AttendanceHeaderDto> CreateAttendanceAsync(CreateAttendanceDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<AttendanceHeaderDto> UpdateAttendanceAsync(int attendanceId, CreateAttendanceDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    Task<List<StudentAttendanceStatisticsDto>> GetStudentAttendanceStatisticsAsync(int sectionId, int semesterId, CancellationToken cancellationToken = default);
}


