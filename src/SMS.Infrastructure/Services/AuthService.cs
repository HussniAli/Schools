using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using SMS.Application.DTOs.Auth;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ITokenBlacklistService _tokenBlacklistService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context,
        IConfiguration configuration,
        ITokenBlacklistService tokenBlacklistService,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _configuration = configuration;
        _tokenBlacklistService = tokenBlacklistService;
        _logger = logger;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        // Try to find user by email first
        var user = await _userManager.FindByEmailAsync(request.EmailOrUsername);
        
        // If not found by email, try to find by username
        if (user == null)
        {
            user = await _userManager.FindByNameAsync(request.EmailOrUsername);
        }
        
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            // Log failed login attempt
            _logger.LogWarning("Failed login attempt for user: {EmailOrUsername}", request.EmailOrUsername);
            throw new UnauthorizedAccessException("Invalid email/username or password");
        }

        if (user.IsDeleted)
        {
            _logger.LogWarning("Login attempt for inactive account: {Email}", user.Email);
            throw new UnauthorizedAccessException("User account is inactive");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = await GenerateAccessTokenAsync(user, roles.ToList());
        var refreshToken = GenerateRefreshToken();

        // Save refresh token
        var refreshTokenEntity = new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            CreatedAt = DateTime.UtcNow
        };

        _context.RefreshTokens.Add(refreshTokenEntity);
        await _context.SaveChangesAsync(cancellationToken);

        // Log successful login
        _logger.LogInformation("Successful login for user: {Email} (ID: {UserId})", user.Email, user.Id);

        var userInfo = await GetUserInfoAsync(user.Id, cancellationToken);

        return new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            User = userInfo
        };
    }

    public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
    {
        var refreshToken = await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken && !rt.IsRevoked && DateTime.UtcNow < rt.ExpiresAt, cancellationToken);

        if (refreshToken == null)
        {
            _logger.LogWarning("Invalid or expired refresh token used");
            throw new UnauthorizedAccessException("Invalid or expired refresh token");
        }

        var user = refreshToken.User;
        var roles = await _userManager.GetRolesAsync(user);
        var oldAccessToken = await GenerateAccessTokenAsync(user, roles.ToList());
        var newRefreshToken = GenerateRefreshToken();

        // Blacklist the old access token (if we had it)
        // In a real scenario, you'd get the old access token from the request
        // For now, we'll generate a new one with the same claims
        var tokenExpiration = DateTime.UtcNow.AddHours(1);

        // Revoke old refresh token
        refreshToken.IsRevoked = true;
        refreshToken.RevokedAt = DateTime.UtcNow;
        refreshToken.ReplacedByToken = newRefreshToken;

        // Create new refresh token
        var newRefreshTokenEntity = new RefreshToken
        {
            Token = newRefreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            CreatedAt = DateTime.UtcNow
        };

        _context.RefreshTokens.Add(newRefreshTokenEntity);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Token refreshed for user: {Email} (ID: {UserId})", user.Email, user.Id);

        var userInfo = await GetUserInfoAsync(user.Id, cancellationToken);

        return new LoginResponseDto
        {
            AccessToken = oldAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = tokenExpiration,
            User = userInfo
        };
    }

    public async Task<bool> RevokeTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var refreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);

        if (refreshToken == null || !refreshToken.IsActive)
        {
            return false;
        }

        refreshToken.IsRevoked = true;
        refreshToken.RevokedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Refresh token revoked for user: {UserId}", refreshToken.UserId);
        
        return true;
    }

    public async Task<UserInfoDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            throw new InvalidOperationException("Email already exists");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            MiddleName = request.MiddleName,
            PhoneNumber = request.PhoneNumber,
            DateOfBirth = request.DateOfBirth,
            CreatedAt = DateTime.UtcNow,
            PreferredLanguage = "en"
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        // Ensure role exists
        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            await _roleManager.CreateAsync(new IdentityRole(request.Role));
        }

        await _userManager.AddToRoleAsync(user, request.Role);

        // Create Student or Teacher record
        if (request.Role == "Student")
        {
            var student = new Student
            {
                UserId = user.Id,
                StudentNumber = $"STU{DateTime.UtcNow.Ticks}",
                FirstName = request.FirstName,
                NationalId = $"NID{DateTime.UtcNow.Ticks}", // Generate unique NationalId if not provided
                CreatedAt = DateTime.UtcNow
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync(cancellationToken);

            // Create emergency contact if provided
            if (!string.IsNullOrWhiteSpace(request.GuardianName) || 
                !string.IsNullOrWhiteSpace(request.GuardianPhone))
            {
                var emergencyContact = new StudentEmergencyContact
                {
                    StudentId = student.Id,
                    Name = request.GuardianName ?? "Emergency Contact",
                    Relation = "Guardian",
                    Phone = request.GuardianPhone ?? "",
                    Address = request.GuardianEmail,
                    CreatedAt = DateTime.UtcNow
                };
                _context.StudentEmergencyContacts.Add(emergencyContact);
            }
        }
        else if (request.Role == "Teacher")
        {
            var teacher = new Teacher
            {
                UserId = user.Id,
                EmployeeNumber = $"TEA{DateTime.UtcNow.Ticks}",
                Specialization = request.Specialization,
                HireDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };
            _context.Teachers.Add(teacher);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return await GetUserInfoAsync(user.Id, cancellationToken);
    }

    public async Task<UserInfoDto> GetUserInfoAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Include(u => u.Student)
            .Include(u => u.Teacher)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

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

    private async Task<string> GenerateAccessTokenAsync(ApplicationUser user, List<string> roles)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("fullName", user.FullName)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}


