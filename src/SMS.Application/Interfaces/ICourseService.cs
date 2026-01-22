using SMS.Application.Common;
using SMS.Application.DTOs.Courses;

namespace SMS.Application.Interfaces;

public interface ICourseService
{
    Task<PagedResult<CourseListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<CourseListDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CourseDetailsDto?> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CourseListDto> CreateAsync(CreateCourseDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<CourseListDto> UpdateAsync(UpdateCourseDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    Task<List<CourseLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
    Task<List<CourseLookupDto>> GetLookupByGradeAsync(int gradeId, CancellationToken cancellationToken = default);
}
