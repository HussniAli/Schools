using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Parents;
using SMS.Application.DTOs.Students;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class ParentService : IParentService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;
    private readonly ILanguageService _languageService;

    public ParentService(
        ApplicationDbContext context,
        IMapper mapper,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment,
        ILanguageService languageService)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _environment = environment;
        _languageService = languageService;
    }

    public async Task<PagedResult<ParentListItemDto>> GetPagedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Parents
            .Include(p => p.User)
            .Include(p => p.Gender)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            // Normalize search term for better matching (supports both Arabic and English)
            var normalizedSearchTerm = NameNormalizer.NormalizeString(paginationParams.SearchTerm);
            query = query.Where(p =>
                (p.FullNameIndex != null && p.FullNameIndex.Contains(normalizedSearchTerm)) ||
                p.FirstName.Contains(paginationParams.SearchTerm) ||
                p.SecondName != null && p.SecondName.Contains(paginationParams.SearchTerm) ||
                p.ThirdName != null && p.ThirdName.Contains(paginationParams.SearchTerm) ||
                p.FourthName != null && p.FourthName.Contains(paginationParams.SearchTerm) ||
                p.ParentNumber.Contains(paginationParams.SearchTerm) ||
                p.NationalId.Contains(paginationParams.SearchTerm) ||
                p.User.Email != null && p.User.Email.Contains(paginationParams.SearchTerm) ||
                p.User.PhoneNumber != null && p.User.PhoneNumber.Contains(paginationParams.SearchTerm));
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
            query = query.OrderByDescending(p => p.CreatedAt);
        }

        var items = await query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(p => new ParentListItemDto
        {
            Id = p.Id,
            ParentNumber = p.ParentNumber,
            FullName = $"{p.FirstName} {p.SecondName} {p.ThirdName} {p.FourthName}".Trim(),
            Email = p.User.Email,
            PhoneNumber = p.User.PhoneNumber,
            NationalId = p.NationalId,
            GenderNameAr = p.Gender?.NameAr,
            PhotoUrl = p.PhotoUrl,
            IsActive = !p.IsDeleted
        }).ToList();

        return new PagedResult<ParentListItemDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<ParentDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var parent = await _context.Parents
            .Include(p => p.User)
            .Include(p => p.Gender)
            .Include(p => p.Nationality)
            .Include(p => p.ParentStudents)
                .ThenInclude(ps => ps.Student)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (parent == null)
            return null;

        var result = new ParentDetailsDto
        {
            Id = parent.Id,
            UserId = parent.UserId,
            ParentNumber = parent.ParentNumber,
            FirstName = parent.FirstName,
            SecondName = parent.SecondName,
            ThirdName = parent.ThirdName,
            FourthName = parent.FourthName,
            FullName = $"{parent.FirstName} {parent.SecondName} {parent.ThirdName} {parent.FourthName}".Trim(),
            GenderId = parent.GenderId,
            GenderNameAr = parent.Gender?.NameAr,
            GenderNameEn = parent.Gender?.NameEn,
            NationalityId = parent.NationalityId,
            NationalityNameAr = parent.Nationality?.NameAr,
            NationalityNameEn = parent.Nationality?.NameEn,
            NationalId = parent.NationalId,
            Address = parent.Address,
            PhotoUrl = parent.PhotoUrl,
            Email = parent.User.Email,
            PhoneNumber = parent.User.PhoneNumber,
            CreatedAt = parent.CreatedAt,
            CreatedBy = parent.CreatedBy,
            ModifiedAt = parent.ModifiedAt,
            ModifiedBy = parent.ModifiedBy,
            Students = parent.ParentStudents
                .Where(ps => !ps.IsDeleted)
                .Select(ps => new ParentStudentDto
                {
                    Id = ps.Id,
                    StudentId = ps.StudentId,
                    StudentNumber = ps.Student.StudentNumber,
                    StudentFullName = $"{ps.Student.FirstName} {ps.Student.SecondName} {ps.Student.ThirdName} {ps.Student.FourthName}".Trim(),
                    RelationshipType = ps.RelationshipType,
                    IsPrimaryContact = ps.IsPrimaryContact
                })
                .ToList()
        };

        return result;
    }

    public async Task<int> UpsertAsync(ParentUpsertDto dto, string userId, CancellationToken cancellationToken = default)
    {
        Parent parent;
        ApplicationUser user;

        if (dto.Id.HasValue && dto.Id.Value > 0)
        {
            // Update existing
            parent = await _context.Parents
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == dto.Id.Value, cancellationToken);

            if (parent == null)
                throw new InvalidOperationException("Parent not found");

            user = parent.User;

            // Update user info
            user.FirstName = dto.FirstName;
            user.LastName = dto.FourthName ?? dto.ThirdName ?? dto.SecondName ?? string.Empty;
            user.MiddleName = dto.SecondName;
            if (!string.IsNullOrEmpty(dto.Email))
                user.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.PhoneNumber))
                user.PhoneNumber = dto.PhoneNumber;
            user.ModifiedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new
            // Check NationalId uniqueness
            if (await _context.Parents.AnyAsync(p => p.NationalId == dto.NationalId, cancellationToken))
            {
                throw new InvalidOperationException("الرقم الوطني موجود مسبقاً");
            }

            // Create user account
            user = new ApplicationUser
            {
                UserName = dto.NationalId,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                FirstName = dto.FirstName,
                LastName = dto.FourthName ?? dto.ThirdName ?? dto.SecondName ?? string.Empty,
                MiddleName = dto.SecondName,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var result = await _userManager.CreateAsync(user, "TempPassword123!"); // TODO: Generate secure password
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            // Generate parent number
            var year = DateTime.Now.Year;
            var parentCount = await _context.Parents.CountAsync(cancellationToken);
            var parentNumber = $"P{year}{parentCount + 1:D6}";

            parent = new Parent
            {
                UserId = user.Id,
                ParentNumber = parentNumber,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Parents.Add(parent);
        }

        // Update parent fields
        parent.FirstName = dto.FirstName;
        parent.SecondName = dto.SecondName;
        parent.ThirdName = dto.ThirdName;
        parent.FourthName = dto.FourthName;
        parent.GenderId = dto.GenderId;
        parent.NationalityId = dto.NationalityId;
        parent.NationalId = dto.NationalId;
        parent.Address = dto.Address;
        parent.ModifiedBy = userId;
        parent.ModifiedAt = DateTime.UtcNow;

        // Update full name index for search (normalized for better searching)
        parent.FullNameIndex = NameNormalizer.NormalizeFullName(
            parent.FirstName,
            parent.SecondName,
            parent.ThirdName,
            parent.FourthName
        );

        // Handle student assignments
        if (dto.StudentIds != null)
        {
            await _context.SaveChangesAsync(cancellationToken); // Save parent first to get ID

            // Get existing parent-student relationships
            var existingRelationships = await _context.ParentStudents
                .Where(ps => ps.ParentId == parent.Id && !ps.IsDeleted)
                .ToListAsync(cancellationToken);

            var existingStudentIds = existingRelationships.Select(ps => ps.StudentId).ToList();
            var newStudentIds = dto.StudentIds.Except(existingStudentIds).ToList();
            var removedStudentIds = existingStudentIds.Except(dto.StudentIds).ToList();

            // Remove relationships that are no longer selected
            foreach (var removedStudentId in removedStudentIds)
            {
                var relationship = existingRelationships.FirstOrDefault(ps => ps.StudentId == removedStudentId);
                if (relationship != null)
                {
                    relationship.IsDeleted = true;
                    relationship.DeletedBy = userId;
                    relationship.DeletedAt = DateTime.UtcNow;
                }
            }

            // Add new relationships
            foreach (var studentId in newStudentIds)
            {
                // Verify student exists
                var studentExists = await _context.Students.AnyAsync(s => s.Id == studentId && !s.IsDeleted, cancellationToken);
                if (!studentExists)
                    continue;

                var relationship = new ParentStudent
                {
                    ParentId = parent.Id,
                    StudentId = studentId,
                    RelationshipType = "Parent", // Default, can be customized
                    IsPrimaryContact = !existingRelationships.Any(ps => ps.IsPrimaryContact && !ps.IsDeleted),
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.ParentStudents.Add(relationship);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return parent.Id;
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var parent = await _context.Parents
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (parent == null)
            return false;

        parent.IsDeleted = true;
        parent.DeletedBy = deletedBy;
        parent.DeletedAt = DateTime.UtcNow;

        // Soft delete user account
        parent.User.IsDeleted = true;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<ParentLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        var parents = await _context.Parents
            .Where(p => !p.IsDeleted)
            .OrderBy(p => p.FirstName)
            .ThenBy(p => p.SecondName)
            .ToListAsync(cancellationToken);

        return parents.Select(p => new ParentLookupDto
        {
            Id = p.Id,
            ParentNumber = p.ParentNumber,
            FullName = $"{p.FirstName} {p.SecondName} {p.ThirdName} {p.FourthName}".Trim()
        }).ToList();
    }

    public async Task<string> UploadPhotoAsync(int parentId, Stream photoStream, string fileName, CancellationToken cancellationToken = default)
    {
        var parent = await _context.Parents.FindAsync(new object[] { parentId }, cancellationToken);
        if (parent == null)
            throw new InvalidOperationException("Parent not found");

        // Create uploads directory if it doesn't exist
        var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "parents");
        if (!Directory.Exists(uploadsPath))
            Directory.CreateDirectory(uploadsPath);

        // Generate unique filename
        var extension = Path.GetExtension(fileName);
        var uniqueFileName = $"{parentId}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsPath, uniqueFileName);

        // Save file
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await photoStream.CopyToAsync(fileStream, cancellationToken);
        }

        // Update parent photo URL
        var photoUrl = $"/uploads/parents/{uniqueFileName}";
        parent.PhotoUrl = photoUrl;
        await _context.SaveChangesAsync(cancellationToken);

        return photoUrl;
    }

    public async Task<List<LookupDto>> GetGendersAsync(CancellationToken cancellationToken = default)
    {
        return await GetLookupsByTypeAsync("Gender", cancellationToken);
    }

    public async Task<List<LookupDto>> GetNationalitiesAsync(CancellationToken cancellationToken = default)
    {
        return await GetLookupsByTypeAsync("Nationality", cancellationToken);
    }


    private async Task<List<LookupDto>> GetLookupsByTypeAsync(string type, CancellationToken cancellationToken)
    {
        var lookups = await _context.Lookups
            .Where(l => l.Type == type && l.IsActive && !l.IsDeleted)
            .OrderBy(l => l.SortOrder)
            .ThenBy(l => l.NameAr)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<LookupDto>>(lookups);
        foreach (var dto in dtos)
        {
            dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        }
        return dtos;
    }

    private System.Linq.Expressions.Expression<Func<Parent, object>> GetSortExpression(string sortBy)
    {
        return sortBy.ToLower() switch
        {
            "parentnumber" => p => p.ParentNumber,
            "firstname" => p => p.FirstName,
            "nationalid" => p => p.NationalId,
            _ => p => p.CreatedAt
        };
    }
}
