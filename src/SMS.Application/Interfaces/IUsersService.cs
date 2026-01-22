using SMS.Application.DTOs.Users;

namespace SMS.Application.Interfaces;

public interface IUsersService
{
    Task<UsersSummaryDto> GetUsersSummaryAsync(CancellationToken cancellationToken = default);
}
