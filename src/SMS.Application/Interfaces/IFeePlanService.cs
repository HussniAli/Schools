using SMS.Application.Common;
using SMS.Application.DTOs.Fees;

namespace SMS.Application.Interfaces;

public interface IFeePlanService
{
    Task<PagedResult<FeePlanListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<FeePlanDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<FeePlanDetailsDto?> GetByStudentAndAcademicYearAsync(int studentId, int academicYearId, CancellationToken cancellationToken = default);
    Task<FeePlanDetailsDto> CreateAsync(CreateFeePlanDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<FeePlanDetailsDto> UpdateAsync(UpdateFeePlanDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
}
