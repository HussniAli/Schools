using SMS.Application.Common;
using SMS.Application.DTOs.AdminUsers;

namespace SMS.Application.Interfaces;

public interface IAdminUserService
{
    Task<PagedResult<AdminUserListItemDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<AdminUserDetailsDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<string> UpsertAsync(AdminUserUpsertDto dto, string userId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, string deletedBy, CancellationToken cancellationToken = default);
}
