using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.AdminUsers;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class AdminUserService : IAdminUserService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminUserService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<PagedResult<AdminUserListItemDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        // Get all users with Admin role
        var adminRole = await _roleManager.FindByNameAsync("Admin");
        if (adminRole == null)
        {
            return new PagedResult<AdminUserListItemDto>
            {
                Items = new List<AdminUserListItemDto>(),
                TotalCount = 0,
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize
            };
        }

        var adminUserIds = await _context.UserRoles
            .Where(ur => ur.RoleId == adminRole.Id)
            .Select(ur => ur.UserId)
            .ToListAsync(cancellationToken);

        var query = _context.Users
            .Where(u => adminUserIds.Contains(u.Id) && !u.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            var searchTerm = paginationParams.SearchTerm;
            query = query.Where(u =>
                u.FirstName.Contains(searchTerm) ||
                u.LastName.Contains(searchTerm) ||
                (u.MiddleName != null && u.MiddleName.Contains(searchTerm)) ||
                u.Email.Contains(searchTerm) ||
                (u.PhoneNumber != null && u.PhoneNumber.Contains(searchTerm)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        if (!string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            query = paginationParams.SortBy.ToLower() switch
            {
                "email" => paginationParams.SortDescending
                    ? query.OrderByDescending(u => u.Email)
                    : query.OrderBy(u => u.Email),
                "fullname" => paginationParams.SortDescending
                    ? query.OrderByDescending(u => u.LastName).ThenByDescending(u => u.FirstName)
                    : query.OrderBy(u => u.LastName).ThenBy(u => u.FirstName),
                "createdat" => paginationParams.SortDescending
                    ? query.OrderByDescending(u => u.CreatedAt)
                    : query.OrderBy(u => u.CreatedAt),
                _ => query.OrderByDescending(u => u.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(u => u.CreatedAt);
        }

        var items = await query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(u => new AdminUserListItemDto
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email ?? string.Empty,
            PhoneNumber = u.PhoneNumber,
            CreatedAt = u.CreatedAt,
            IsActive = !u.IsDeleted
        }).ToList();

        return new PagedResult<AdminUserListItemDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<AdminUserDetailsDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);

        if (user == null)
            return null;

        // Verify user has Admin role
        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains("Admin"))
        {
            return null;
        }

        return new AdminUserDetailsDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            MiddleName = user.MiddleName,
            LastName = user.LastName,
            FullName = user.FullName,
            DateOfBirth = user.DateOfBirth,
            Address = user.Address,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            ProfilePicture = user.ProfilePicture,
            PreferredLanguage = user.PreferredLanguage,
            CreatedAt = user.CreatedAt,
            CreatedBy = null, // ApplicationUser doesn't have CreatedBy
            ModifiedAt = user.ModifiedAt,
            ModifiedBy = null, // ApplicationUser doesn't have ModifiedBy
            IsDeleted = user.IsDeleted
        };
    }

    public async Task<string> UpsertAsync(AdminUserUpsertDto dto, string userId, CancellationToken cancellationToken = default)
    {
        ApplicationUser user;

        if (!string.IsNullOrEmpty(dto.Id))
        {
            // Update existing
            user = await _userManager.FindByIdAsync(dto.Id);
            if (user == null || user.IsDeleted)
            {
                throw new InvalidOperationException("Admin user not found");
            }

            // Verify user has Admin role
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("Admin"))
            {
                throw new InvalidOperationException("User is not an admin");
            }

            // Update user info
            user.FirstName = dto.FirstName;
            user.MiddleName = dto.MiddleName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.UserName = dto.Email; // Keep username in sync with email
            user.PhoneNumber = dto.PhoneNumber;
            user.DateOfBirth = dto.DateOfBirth;
            user.Address = dto.Address;
            user.PreferredLanguage = dto.PreferredLanguage;
            user.ModifiedAt = DateTime.UtcNow;

            // Update password if provided
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, dto.Password);
                if (!passwordResult.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to update password: {string.Join(", ", passwordResult.Errors.Select(e => e.Description))}");
                }
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to update admin user: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");
            }
        }
        else
        {
            // Create new
            // Check if email already exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already exists");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new InvalidOperationException("Password is required for new admin users");
            }

            // Create user account
            user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                MiddleName = dto.MiddleName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                DateOfBirth = dto.DateOfBirth,
                Address = dto.Address,
                PreferredLanguage = dto.PreferredLanguage,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create admin user: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
            }

            // Ensure Admin role exists
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Assign Admin role
            var addRoleResult = await _userManager.AddToRoleAsync(user, "Admin");
            if (!addRoleResult.Succeeded)
            {
                // If role assignment fails, delete the user to maintain consistency
                await _userManager.DeleteAsync(user);
                throw new InvalidOperationException($"Failed to assign Admin role: {string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return user.Id;
    }

    public async Task<bool> DeleteAsync(string id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null || user.IsDeleted)
        {
            return false;
        }

        // Verify user has Admin role
        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains("Admin"))
        {
            return false;
        }

        // Soft delete
        user.IsDeleted = true;
        user.ModifiedAt = DateTime.UtcNow;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return false;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
