using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.SystemSummary;
using SMS.Application.Interfaces;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

/// <summary>
/// Service for getting system-wide summary statistics
/// </summary>
public class SystemSummaryService : ISystemSummaryService
{
    private readonly ApplicationDbContext _context;
    private readonly RoleManager<IdentityRole> _roleManager;

    public SystemSummaryService(
        ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _roleManager = roleManager;
    }

    /// <summary>
    /// Get summary counts for all system modules
    /// </summary>
    public async Task<SystemSummaryDto> GetSystemSummaryAsync(CancellationToken cancellationToken = default)
    {
        // Execute count queries sequentially to avoid DbContext concurrency issues
        var educationalStages = await _context.EducationalStages.CountAsync(cancellationToken);
        var schools = await _context.Schools.CountAsync(cancellationToken);
        var academicYears = await _context.AcademicYears.CountAsync(cancellationToken);
        var grades = await _context.Grades.CountAsync(cancellationToken);
        var sections = await _context.Sections.CountAsync(cancellationToken);
        var subjects = await _context.Subjects.CountAsync(cancellationToken);
        var courses = await _context.Courses.CountAsync(cancellationToken);
        var schedules = await _context.Schedules.CountAsync(cancellationToken);
        var fees = await _context.Fees.CountAsync(cancellationToken);
        var evaluationCriteria = await _context.Lookups
            .Where(l => l.Type == "EvaluationCriteria")
            .CountAsync(cancellationToken);
        var enrollments = await _context.Enrollments.CountAsync(cancellationToken);
        var roles = await _roleManager.Roles.CountAsync(cancellationToken);

        return new SystemSummaryDto
        {
            EducationalStages = educationalStages,
            SchoolData = schools,
            AcademicYears = academicYears,
            Grades = grades,
            Sections = sections,
            Subjects = subjects,
            FinancialYears = academicYears, // Same as academic years
            Permissions = roles,
            Courses = courses,
            Schedules = schedules,
            Fees = fees,
            EvaluationCriteria = evaluationCriteria,
            StudentPromotions = enrollments
        };
    }
}
