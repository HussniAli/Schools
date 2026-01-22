using SMS.Application.Common;
using SMS.Application.DTOs.Classes;

namespace SMS.Application.Interfaces;

public interface IClassService
{
    Task<PagedResult<ClassDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<ClassDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ClassDto>> GetByGradeIdAsync(int gradeId, CancellationToken cancellationToken = default);
    Task<ClassDto> CreateAsync(CreateClassDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<ClassDto> UpdateAsync(UpdateClassDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
}


