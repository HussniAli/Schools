using SMS.Application.Common;
using SMS.Application.DTOs.EducationalStages;

namespace SMS.Application.Interfaces;

public interface IEducationalStageService
{
    Task<List<AcademicYearLookupDto>> GetAcademicYearLookupAsync(CancellationToken cancellationToken = default);
    Task<List<EducationalStageLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<EducationalStageListDto>> GetPagedAsync(EducationalStageListQuery query, CancellationToken cancellationToken = default);
    Task<EducationalStageDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(EducationalStageUpsertDto dto, string userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, EducationalStageUpsertDto dto, string userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, string userId, CancellationToken cancellationToken = default);
    Task GenerateTimetableAsync(int id, CancellationToken cancellationToken = default);
    Task<byte[]> ExportPdfAsync(int id, CancellationToken cancellationToken = default);
    Task<byte[]> ExportExcelAsync(int id, CancellationToken cancellationToken = default);
}
