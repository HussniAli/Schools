using SMS.Application.Common;
using SMS.Application.DTOs.Subjects;

namespace SMS.Application.Interfaces;

public interface ISubjectService
{
    Task<PagedResult<SubjectListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<SubjectDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<SubjectDetailsDto> CreateAsync(CreateSubjectDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<SubjectDetailsDto> UpdateAsync(UpdateSubjectDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    Task<List<SubjectLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
}


