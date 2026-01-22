using SMS.Application.DTOs.Auth;

namespace SMS.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> RevokeTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<UserInfoDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<UserInfoDto> GetUserInfoAsync(string userId, CancellationToken cancellationToken = default);
}


