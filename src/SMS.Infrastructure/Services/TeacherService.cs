using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMS.Domain.Entities;
using SMS.Application.Common;
using SMS.Application.DTOs.Teachers;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class TeacherService : ITeacherService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IWebHostEnvironment _environment;

    public TeacherService(
        ApplicationDbContext context,
        IMapper mapper,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IWebHostEnvironment environment)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _roleManager = roleManager;
        _environment = environment;
    }

    public async Task<PagedResult<TeacherListItemDto>> GetPagedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Teachers
            .Include(t => t.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            var searchTerm = paginationParams.SearchTerm.ToLower();
            query = query.Where(t =>
                t.EmployeeNumber.Contains(searchTerm) ||
                t.User.FirstName.Contains(searchTerm) ||
                t.User.LastName.Contains(searchTerm) ||
                t.User.MiddleName != null && t.User.MiddleName.Contains(searchTerm) ||
                t.User.Email != null && t.User.Email.Contains(searchTerm) ||
                t.User.PhoneNumber != null && t.User.PhoneNumber.Contains(searchTerm) ||
                t.Specialization != null && t.Specialization.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        if (!string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            query = paginationParams.SortDescending
                ? query.OrderByDescending(GetSortExpression(paginationParams.SortBy))
                : query.OrderBy(GetSortExpression(paginationParams.SortBy));
        }
        else
        {
            query = query.OrderByDescending(t => t.CreatedAt);
        }

        var items = await query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(t => new TeacherListItemDto
        {
            Id = t.Id,
            EmployeeNumber = t.EmployeeNumber,
            FullName = t.User.FullName,
            Email = t.User.Email,
            PhoneNumber = t.User.PhoneNumber,
            Specialization = t.Specialization,
            HireDate = t.HireDate,
            Qualifications = t.Qualifications,
            IsActive = !t.IsDeleted
        }).ToList();

        return new PagedResult<TeacherListItemDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<TeacherDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var teacher = await _context.Teachers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (teacher == null)
            return null;

        return new TeacherDetailsDto
        {
            Id = teacher.Id,
            UserId = teacher.UserId,
            EmployeeNumber = teacher.EmployeeNumber,
            FirstName = teacher.User.FirstName,
            MiddleName = teacher.User.MiddleName,
            LastName = teacher.User.LastName,
            FullName = teacher.User.FullName,
            DateOfBirth = teacher.User.DateOfBirth,
            Address = teacher.User.Address,
            Specialization = teacher.Specialization,
            HireDate = teacher.HireDate,
            Qualifications = teacher.Qualifications,
            Email = teacher.User.Email,
            PhoneNumber = teacher.User.PhoneNumber,
            ProfilePicture = teacher.User.ProfilePicture,
            CreatedAt = teacher.CreatedAt,
            CreatedBy = teacher.CreatedBy,
            ModifiedAt = teacher.ModifiedAt,
            ModifiedBy = teacher.ModifiedBy
        };
    }

    public async Task<int> UpsertAsync(TeacherUpsertDto dto, string userId, CancellationToken cancellationToken = default)
    {
        Teacher teacher;
        ApplicationUser user;

        if (dto.Id.HasValue && dto.Id.Value > 0)
        {
            // Update existing
            teacher = await _context.Teachers
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == dto.Id.Value, cancellationToken);

            if (teacher == null)
                throw new InvalidOperationException("Teacher not found");

            user = teacher.User;

            // Update user info
            user.FirstName = dto.FirstName;
            user.MiddleName = dto.MiddleName;
            user.LastName = dto.LastName;
            user.DateOfBirth = dto.DateOfBirth;
            user.Address = dto.Address;
            if (!string.IsNullOrEmpty(dto.Email))
                user.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.PhoneNumber))
                user.PhoneNumber = dto.PhoneNumber;
            user.ModifiedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new
            // Check EmployeeNumber uniqueness
            if (await _context.Teachers.AnyAsync(t => t.EmployeeNumber == dto.EmployeeNumber, cancellationToken))
            {
                throw new InvalidOperationException("رقم الموظف موجود مسبقاً");
            }

            // Create user account
            user = new ApplicationUser
            {
                UserName = dto.EmployeeNumber,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                FirstName = dto.FirstName,
                MiddleName = dto.MiddleName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Address = dto.Address,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var result = await _userManager.CreateAsync(user, "TempPassword123!"); // TODO: Generate secure password
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            // Add to Teacher role
            if (!await _userManager.IsInRoleAsync(user, "Teacher"))
            {
                if (!await _roleManager.RoleExistsAsync("Teacher"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Teacher"));
                }
                await _userManager.AddToRoleAsync(user, "Teacher");
            }

            teacher = new Teacher
            {
                UserId = user.Id,
                EmployeeNumber = dto.EmployeeNumber,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Teachers.Add(teacher);
        }

        // Update teacher fields
        teacher.EmployeeNumber = dto.EmployeeNumber;
        teacher.Specialization = dto.Specialization;
        teacher.HireDate = dto.HireDate;
        teacher.Qualifications = dto.Qualifications;
        teacher.ModifiedBy = userId;
        teacher.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return teacher.Id;
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var teacher = await _context.Teachers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (teacher == null)
            return false;

        teacher.IsDeleted = true;
        teacher.DeletedBy = deletedBy;
        teacher.DeletedAt = DateTime.UtcNow;

        // Soft delete user account
        teacher.User.IsDeleted = true;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<TeacherLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        var teachers = await _context.Teachers
            .Include(t => t.User)
            .Where(t => !t.IsDeleted)
            .OrderBy(t => t.User.FirstName)
            .ThenBy(t => t.User.LastName)
            .ToListAsync(cancellationToken);

        return teachers.Select(t => new TeacherLookupDto
        {
            Id = t.Id,
            EmployeeNumber = t.EmployeeNumber,
            FullName = t.User.FullName
        }).ToList();
    }

    public async Task<string> UploadPhotoAsync(int teacherId, Stream photoStream, string fileName, CancellationToken cancellationToken = default)
    {
        var teacher = await _context.Teachers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == teacherId, cancellationToken);
        
        if (teacher == null)
            throw new InvalidOperationException("Teacher not found");

        // Create uploads directory if it doesn't exist
        var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "teachers");
        if (!Directory.Exists(uploadsPath))
            Directory.CreateDirectory(uploadsPath);

        // Generate unique filename
        var extension = Path.GetExtension(fileName);
        var uniqueFileName = $"{teacherId}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsPath, uniqueFileName);

        // Save file
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await photoStream.CopyToAsync(fileStream, cancellationToken);
        }

        // Update teacher photo URL
        var photoUrl = $"/uploads/teachers/{uniqueFileName}";
        teacher.User.ProfilePicture = photoUrl;
        await _context.SaveChangesAsync(cancellationToken);

        return photoUrl;
    }

    public async Task<List<TeacherAssignmentDto>> GetTeacherAssignmentsAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        var assignments = await _context.TeacherAssignments
            .Include(ta => ta.Teacher)
                .ThenInclude(t => t.User)
            .Include(ta => ta.Section)
                .ThenInclude(s => s.Grade)
            .Include(ta => ta.Subject)
            .Where(ta => ta.TeacherId == teacherId && !ta.IsDeleted)
            .ToListAsync(cancellationToken);

        return assignments.Select(ta => new TeacherAssignmentDto
        {
            Id = ta.Id,
            TeacherId = ta.TeacherId,
            TeacherName = ta.Teacher.User.FullName,
            ClassId = ta.SectionId,
            ClassName = $"{ta.Section.Grade.NameAr} - {ta.Section.NameAr}",
            SubjectId = ta.SubjectId,
            SubjectName = ta.Subject.NameAr,
            AcademicYear = ta.AcademicYear,
            IsActive = ta.IsActive
        }).ToList();
    }

    public async Task<TeacherAssignmentDto> AssignTeacherAsync(CreateTeacherAssignmentDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        var assignment = new TeacherAssignment
        {
            TeacherId = dto.TeacherId,
            SectionId = dto.ClassId,
            SubjectId = dto.SubjectId,
            AcademicYear = dto.AcademicYear,
            IsActive = true,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };

        _context.TeacherAssignments.Add(assignment);
        await _context.SaveChangesAsync(cancellationToken);

        var result = await _context.TeacherAssignments
            .Include(ta => ta.Teacher)
                .ThenInclude(t => t.User)
            .Include(ta => ta.Section)
                .ThenInclude(s => s.Grade)
            .Include(ta => ta.Subject)
            .FirstOrDefaultAsync(ta => ta.Id == assignment.Id, cancellationToken);

        if (result == null)
            throw new InvalidOperationException("Failed to create assignment");

        return new TeacherAssignmentDto
        {
            Id = result.Id,
            TeacherId = result.TeacherId,
            TeacherName = result.Teacher.User.FullName,
            ClassId = result.SectionId,
            ClassName = $"{result.Section.Grade.NameAr} - {result.Section.NameAr}",
            SubjectId = result.SubjectId,
            SubjectName = result.Subject.NameAr,
            AcademicYear = result.AcademicYear,
            IsActive = result.IsActive
        };
    }

    public async Task<bool> RemoveAssignmentAsync(int assignmentId, string deletedBy, CancellationToken cancellationToken = default)
    {
        var assignment = await _context.TeacherAssignments
            .FirstOrDefaultAsync(ta => ta.Id == assignmentId, cancellationToken);

        if (assignment == null)
            return false;

        assignment.IsDeleted = true;
        assignment.DeletedBy = deletedBy;
        assignment.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private System.Linq.Expressions.Expression<Func<Teacher, object>> GetSortExpression(string sortBy)
    {
        return sortBy.ToLower() switch
        {
            "employeenumber" => t => t.EmployeeNumber,
            "fullname" => t => t.User.FirstName,
            "specialization" => t => t.Specialization ?? string.Empty,
            "hiredate" => t => t.HireDate ?? DateTime.MinValue,
            _ => t => t.CreatedAt
        };
    }
}
