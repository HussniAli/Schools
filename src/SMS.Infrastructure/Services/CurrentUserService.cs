using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Auth;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

/// <summary>
/// Service for accessing current authenticated user information
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
        _context = context;
    }

    public string? UserId => _httpContextAccessor.HttpContext?.User
        .FindFirst(JwtRegisteredClaimNames.Sub)?.Value 
        ?? _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    public string? Email => _httpContextAccessor.HttpContext?.User
        .FindFirst(JwtRegisteredClaimNames.Email)?.Value
        ?? _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;

    public string? FullName => _httpContextAccessor.HttpContext?.User
        .FindFirst("fullName")?.Value;

    public List<string> Roles
    {
        get
        {
            var roles = _httpContextAccessor.HttpContext?.User
                .FindAll(ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();
            return roles ?? new List<string>();
        }
    }

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    public bool IsInRole(string role)
    {
        return _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
    }

    public bool IsInAnyRole(params string[] roles)
    {
        if (roles == null || roles.Length == 0)
            return false;

        return roles.Any(role => IsInRole(role));
    }

    public async Task<UserInfoDto> GetCurrentUserInfoAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(UserId))
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }

        var user = await _context.Users
            .Include(u => u.Student)
            .Include(u => u.Teacher)
            .Include(u => u.Parent)
            .FirstOrDefaultAsync(u => u.Id == UserId, cancellationToken);

        if (user == null)
        {
            throw new InvalidOperationException("User not found");
        }

        var roles = await _userManager.GetRolesAsync(user);

        // Determine profile picture: use Student.PhotoUrl for students, otherwise User.ProfilePicture
        var profilePicture = user.ProfilePicture;
        if (user.Student != null && !string.IsNullOrEmpty(user.Student.PhotoUrl))
        {
            profilePicture = user.Student.PhotoUrl;
        }

        return new UserInfoDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            ProfilePicture = profilePicture,
            Roles = roles.ToList(),
            PreferredLanguage = user.PreferredLanguage,
            StudentId = user.Student?.Id,
            TeacherId = user.Teacher?.Id
        };
    }

    public async Task<int?> GetCurrentTeacherIdAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(UserId))
        {
            return null;
        }

        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.UserId == UserId, cancellationToken);

        return teacher?.Id;
    }

    public async Task<int?> GetCurrentStudentIdAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(UserId))
        {
            return null;
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.UserId == UserId, cancellationToken);

        return student?.Id;
    }

    public async Task<bool> UpdateLanguagePreferenceAsync(UpdateLanguagePreferenceDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(UserId))
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }

        // Validate language
        if (string.IsNullOrWhiteSpace(dto.Language) || (dto.Language != "ar" && dto.Language != "en"))
        {
            throw new ArgumentException("Language must be either 'ar' or 'en'", nameof(dto));
        }

        var user = await _userManager.FindByIdAsync(UserId);
        if (user == null)
        {
            throw new InvalidOperationException("User not found");
        }

        user.PreferredLanguage = dto.Language;
        user.ModifiedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }
}
