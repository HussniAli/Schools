using SMS.Application.DTOs.Auth;

namespace SMS.Application.Interfaces;

/// <summary>
/// Service for accessing current authenticated user information
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Gets the current user's ID from claims
    /// </summary>
    string? UserId { get; }
    
    /// <summary>
    /// Gets the current user's email from claims
    /// </summary>
    string? Email { get; }
    
    /// <summary>
    /// Gets the current user's full name from claims
    /// </summary>
    string? FullName { get; }
    
    /// <summary>
    /// Gets the current user's roles from claims
    /// </summary>
    List<string> Roles { get; }
    
    /// <summary>
    /// Checks if user is authenticated
    /// </summary>
    bool IsAuthenticated { get; }
    
    /// <summary>
    /// Checks if user has a specific role
    /// </summary>
    bool IsInRole(string role);
    
    /// <summary>
    /// Checks if user has any of the specified roles
    /// </summary>
    bool IsInAnyRole(params string[] roles);
    
    /// <summary>
    /// Gets full user information from database
    /// </summary>
    Task<UserInfoDto> GetCurrentUserInfoAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets the current teacher's ID from database
    /// </summary>
    Task<int?> GetCurrentTeacherIdAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets the current student's ID from database
    /// </summary>
    Task<int?> GetCurrentStudentIdAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Updates the current user's language preference
    /// </summary>
    Task<bool> UpdateLanguagePreferenceAsync(UpdateLanguagePreferenceDto dto, CancellationToken cancellationToken = default);
}
