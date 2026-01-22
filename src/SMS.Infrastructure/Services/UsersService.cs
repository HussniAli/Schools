using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Users;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class UsersService : IUsersService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<UsersSummaryDto> GetUsersSummaryAsync(CancellationToken cancellationToken = default)
    {
        // Get all active (non-deleted) users
        var activeUsers = await _context.Users
            .Where(u => !u.IsDeleted)
            .ToListAsync(cancellationToken);

        // Get all roles
        var adminRole = await _roleManager.FindByNameAsync("Admin");
        var teacherRole = await _roleManager.FindByNameAsync("Teacher");
        var studentRole = await _roleManager.FindByNameAsync("Student");
        var managerRole = await _roleManager.FindByNameAsync("Manager");
        var counselorRole = await _roleManager.FindByNameAsync("Counselor");

        // Get user role mappings
        var userRoles = await _context.UserRoles.ToListAsync(cancellationToken);

        // Count users by role
        var adminsCount = adminRole != null 
            ? userRoles.Count(ur => ur.RoleId == adminRole.Id && activeUsers.Any(u => u.Id == ur.UserId))
            : 0;

        var teachersCount = teacherRole != null
            ? userRoles.Count(ur => ur.RoleId == teacherRole.Id && activeUsers.Any(u => u.Id == ur.UserId))
            : 0;

        var studentsCount = studentRole != null
            ? userRoles.Count(ur => ur.RoleId == studentRole.Id && activeUsers.Any(u => u.Id == ur.UserId))
            : 0;

        var managersCount = managerRole != null
            ? userRoles.Count(ur => ur.RoleId == managerRole.Id && activeUsers.Any(u => u.Id == ur.UserId))
            : 0;

        var counselorsCount = counselorRole != null
            ? userRoles.Count(ur => ur.RoleId == counselorRole.Id && activeUsers.Any(u => u.Id == ur.UserId))
            : 0;

        // Count active parents (from Parent table)
        var parentsCount = await _context.Parents
            .Where(p => !p.IsDeleted)
            .CountAsync(cancellationToken);

        return new UsersSummaryDto
        {
            Parents = parentsCount,
            Teachers = teachersCount,
            Students = studentsCount,
            Admins = adminsCount,
            Managers = managersCount,
            Counselors = counselorsCount
        };
    }
}
