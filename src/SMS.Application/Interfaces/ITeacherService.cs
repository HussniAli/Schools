using SMS.Application.Common;
using SMS.Application.DTOs.Teachers;

namespace SMS.Application.Interfaces;

public interface ITeacherService
{
    Task<PagedResult<TeacherListItemDto>> GetPagedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<TeacherDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> UpsertAsync(TeacherUpsertDto dto, string userId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    Task<List<TeacherLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
    Task<string> UploadPhotoAsync(int teacherId, Stream photoStream, string fileName, CancellationToken cancellationToken = default);
    
    // Assignment methods
    Task<List<TeacherAssignmentDto>> GetTeacherAssignmentsAsync(int teacherId, CancellationToken cancellationToken = default);
    Task<TeacherAssignmentDto> AssignTeacherAsync(CreateTeacherAssignmentDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<bool> RemoveAssignmentAsync(int assignmentId, string deletedBy, CancellationToken cancellationToken = default);
}


