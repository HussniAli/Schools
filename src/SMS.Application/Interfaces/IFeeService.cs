using SMS.Application.Common;
using SMS.Application.DTOs.Fees;

namespace SMS.Application.Interfaces;

public interface IFeeService
{
    Task<PagedResult<FeeListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<FeeDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<FeeDetailsDto> CreateAsync(CreateFeeDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<FeeDetailsDto> UpdateAsync(UpdateFeeDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    Task<List<FeeLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
}
