using SMS.Application.Common;
using SMS.Application.DTOs.AcademicYears;

namespace SMS.Application.Interfaces;

public interface IAcademicYearService
{
    Task<PagedResult<AcademicYearListDto>> GetYearsAsync(AcademicYearListQuery query, CancellationToken cancellationToken = default);
    Task<AcademicYearDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> AddEditAsync(AcademicYearAddEditDto dto, CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetLookupAsync(string? searchTerm, int max = 50, CancellationToken cancellationToken = default);
}
