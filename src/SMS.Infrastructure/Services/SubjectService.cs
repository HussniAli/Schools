using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Subjects;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class SubjectService : ISubjectService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILanguageService _languageService;

    public SubjectService(ApplicationDbContext context, IMapper mapper, ILanguageService languageService)
    {
        _context = context;
        _mapper = mapper;
        _languageService = languageService;
    }

    public async Task<PagedResult<SubjectListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Subjects.AsQueryable();

        // Search by NameAr or NameEn
        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            var searchTerm = paginationParams.SearchTerm.ToLower();
            query = query.Where(s => 
                s.NameAr.Contains(searchTerm) ||
                s.NameEn.ToLower().Contains(searchTerm) ||
                s.Code.Contains(searchTerm) ||
                s.ShortName.Contains(searchTerm));
        }

        // Sorting
        if (!string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            query = paginationParams.SortBy.ToLower() switch
            {
                "code" => paginationParams.SortDescending 
                    ? query.OrderByDescending(s => s.Code)
                    : query.OrderBy(s => s.Code),
                "namear" => paginationParams.SortDescending
                    ? query.OrderByDescending(s => s.NameAr)
                    : query.OrderBy(s => s.NameAr),
                "nameen" => paginationParams.SortDescending
                    ? query.OrderByDescending(s => s.NameEn)
                    : query.OrderBy(s => s.NameEn),
                "subjecttype" => paginationParams.SortDescending
                    ? query.OrderByDescending(s => s.SubjectType)
                    : query.OrderBy(s => s.SubjectType),
                "createddate" => paginationParams.SortDescending
                    ? query.OrderByDescending(s => s.CreatedDate)
                    : query.OrderBy(s => s.CreatedDate),
                _ => query.OrderBy(s => s.Code)
            };
        }
        else
        {
            // Default sorting by Code
            query = query.OrderBy(s => s.Code);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<SubjectListDto>>(items);
        
        // Set SubjectTypeName and localized Name for display
        foreach (var dto in dtos)
        {
            dto.SubjectTypeName = dto.SubjectType == SubjectType.Scientific ? "علمية" : "أدبية";
            dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        }

        return new PagedResult<SubjectListDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<SubjectDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var subject = await _context.Subjects
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (subject == null)
            return null;

        var dto = _mapper.Map<SubjectDetailsDto>(subject);
        dto.SubjectTypeName = dto.SubjectType == SubjectType.Scientific ? "علمية" : "أدبية";
        dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        return dto;
    }

    public async Task<SubjectDetailsDto> CreateAsync(CreateSubjectDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        // Check if Code already exists
        var codeExists = await _context.Subjects
            .AnyAsync(s => s.Code == dto.Code, cancellationToken);
        
        if (codeExists)
        {
            throw new InvalidOperationException($"Subject with code '{dto.Code}' already exists.");
        }

        var subject = _mapper.Map<Subject>(dto);
        subject.CreatedBy = createdBy;
        subject.CreatedAt = DateTime.UtcNow;
        subject.CreatedDate = DateTime.UtcNow;
        subject.IsDeleted = false;

        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(subject.Id, cancellationToken) 
            ?? throw new InvalidOperationException("Failed to retrieve created subject");
    }

    public async Task<SubjectDetailsDto> UpdateAsync(UpdateSubjectDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var subject = await _context.Subjects
            .FirstOrDefaultAsync(s => s.Id == dto.Id, cancellationToken);
        
        if (subject == null)
        {
            throw new InvalidOperationException("Subject not found");
        }

        // Check if Code already exists (excluding current subject)
        var codeExists = await _context.Subjects
            .AnyAsync(s => s.Code == dto.Code && s.Id != dto.Id, cancellationToken);
        
        if (codeExists)
        {
            throw new InvalidOperationException($"Subject with code '{dto.Code}' already exists.");
        }

        _mapper.Map(dto, subject);
        subject.ModifiedBy = modifiedBy;
        subject.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(subject.Id, cancellationToken) 
            ?? throw new InvalidOperationException("Failed to retrieve updated subject");
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var subject = await _context.Subjects
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        
        if (subject == null)
        {
            return false;
        }

        // Check if subject is used in any assignments, homeworks, or exams
        var hasAssignments = await _context.TeacherAssignments
            .AnyAsync(ta => ta.SubjectId == id, cancellationToken);
        
        var hasHomeworks = await _context.Homeworks
            .AnyAsync(h => h.SubjectId == id, cancellationToken);
        
        // Check if subject is used in any courses that have exams
        var hasExams = await _context.Courses
            .Where(c => c.SubjectId == id)
            .Join(_context.Exams, c => c.Id, e => e.CourseId, (c, e) => e)
            .AnyAsync(cancellationToken);

        if (hasAssignments || hasHomeworks || hasExams)
        {
            throw new InvalidOperationException("Cannot delete subject because it is being used in assignments, homeworks, or exams.");
        }

        subject.IsDeleted = true;
        subject.DeletedBy = deletedBy;
        subject.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<SubjectLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        var subjects = await _context.Subjects
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.Code)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<SubjectLookupDto>>(subjects);
        foreach (var dto in dtos)
        {
            dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        }
        return dtos;
    }
}
