using SMS.Application.Common;
using SMS.Application.DTOs.Grades;

namespace SMS.Application.Interfaces;

public interface IGradeService
{
    Task<PagedResult<GradeDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<GradeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<GradeDto> CreateAsync(CreateGradeDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<GradeDto> UpdateAsync(UpdateGradeDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    
    // Grades & Sections Management methods
    Task<GradeDetailsDto?> GetGradeDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<int> UpsertGradeAsync(GradeUpsertDto dto, CancellationToken cancellationToken = default);
    Task<bool> HasSectionsAsync(int gradeId, CancellationToken cancellationToken = default);
    
    // Lookup methods
    Task<List<GradeLookupDto>> GetLookupAsync(int? stageId = null, CancellationToken cancellationToken = default);
}


