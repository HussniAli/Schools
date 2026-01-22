using SMS.Application.Common;
using SMS.Application.DTOs.Homework;

namespace SMS.Application.Interfaces;

public interface IHomeworkService
{
    Task<PagedResult<HomeworkDto>> GetAllAsync(PaginationParams paginationParams, int? classId = null, int? subjectId = null, CancellationToken cancellationToken = default);
    Task<HomeworkDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<HomeworkDto> CreateAsync(CreateHomeworkDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    
    // Submissions
    Task<List<HomeworkSubmissionDto>> GetSubmissionsAsync(int homeworkId, CancellationToken cancellationToken = default);
    Task<List<HomeworkSubmissionDto>> GetStudentSubmissionsAsync(int studentId, CancellationToken cancellationToken = default);
    Task<HomeworkSubmissionDto> SubmitHomeworkAsync(int studentId, SubmitHomeworkDto dto, CancellationToken cancellationToken = default);
    Task<HomeworkSubmissionDto> GradeSubmissionAsync(GradeHomeworkDto dto, int teacherId, CancellationToken cancellationToken = default);
}


