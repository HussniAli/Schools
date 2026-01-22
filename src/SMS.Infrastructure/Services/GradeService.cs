using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Grades;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class GradeService : IGradeService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILanguageService _languageService;

    public GradeService(ApplicationDbContext context, IMapper mapper, ILanguageService languageService)
    {
        _context = context;
        _mapper = mapper;
        _languageService = languageService;
    }

    public async Task<PagedResult<GradeDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Grades
            .Include(g => g.School)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            query = query.Where(g => 
                g.NameEn.Contains(paginationParams.SearchTerm) ||
                g.NameAr.Contains(paginationParams.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(g => g.Level)
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<GradeDto>>(items);
        foreach (var dto in dtos)
        {
            dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        }
        
        return new PagedResult<GradeDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<GradeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var grade = await _context.Grades
            .Include(g => g.School)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

        if (grade == null) return null;
        
        var dto = _mapper.Map<GradeDto>(grade);
        dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        return dto;
    }

    public async Task<GradeDto> CreateAsync(CreateGradeDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        var grade = _mapper.Map<Grade>(dto);
        grade.CreatedBy = createdBy;
        grade.CreatedAt = DateTime.UtcNow;

        _context.Grades.Add(grade);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<GradeDto>(await GetByIdAsync(grade.Id, cancellationToken));
    }

    public async Task<GradeDto> UpdateAsync(UpdateGradeDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var grade = await _context.Grades.FindAsync(new object[] { dto.Id }, cancellationToken);
        
        if (grade == null)
        {
            throw new InvalidOperationException("Grade not found");
        }

        _mapper.Map(dto, grade);
        grade.ModifiedBy = modifiedBy;
        grade.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<GradeDto>(await GetByIdAsync(grade.Id, cancellationToken));
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var grade = await _context.Grades.FindAsync(new object[] { id }, cancellationToken);
        
        if (grade == null)
        {
            return false;
        }

        grade.IsDeleted = true;
        grade.DeletedBy = deletedBy;
        grade.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<GradeDetailsDto?> GetGradeDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        var grade = await _context.Grades
            .FirstOrDefaultAsync(g => g.Id == id && !g.IsDeleted, cancellationToken);

        if (grade == null)
            return null;

        return new GradeDetailsDto
        {
            Id = grade.Id,
            StageId = grade.StageId ?? 0,
            NameAr = grade.NameAr,
            NameEn = grade.NameEn,
            SortOrder = grade.SortOrder > 0 ? grade.SortOrder : grade.Level,
            IsActive = grade.IsActive && !grade.IsDeleted
        };
    }

    public async Task<int> UpsertGradeAsync(GradeUpsertDto dto, CancellationToken cancellationToken = default)
    {
        Grade grade;

        if (dto.Id.HasValue && dto.Id.Value > 0)
        {
            // Update existing
            grade = await _context.Grades
                .FirstOrDefaultAsync(g => g.Id == dto.Id.Value && !g.IsDeleted, cancellationToken);

            if (grade == null)
                throw new InvalidOperationException("Grade not found");

            grade.NameAr = dto.NameAr;
            grade.NameEn = dto.NameEn ?? string.Empty;
            grade.SortOrder = dto.SortOrder;
            grade.StageId = dto.StageId;
            grade.IsActive = dto.IsActive;
            grade.ModifiedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new
            grade = new Grade
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn ?? string.Empty,
                SortOrder = dto.SortOrder,
                Level = dto.SortOrder, // Keep Level for backward compatibility
                StageId = dto.StageId,
                IsActive = dto.IsActive,
                SchoolId = 1, // TODO: Get from context or configuration
                CreatedAt = DateTime.UtcNow
            };

            _context.Grades.Add(grade);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return grade.Id;
    }

    public async Task<bool> HasSectionsAsync(int gradeId, CancellationToken cancellationToken = default)
    {
        return await _context.Sections
            .AnyAsync(c => c.GradeId == gradeId && !c.IsDeleted, cancellationToken);
    }

    public async Task<List<GradeLookupDto>> GetLookupAsync(int? stageId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Grades
            .Where(g => g.IsActive && !g.IsDeleted)
            .AsQueryable();

        if (stageId.HasValue)
        {
            query = query.Where(g => g.StageId == stageId.Value);
        }

        var grades = await query
            .OrderBy(g => g.Level)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<GradeLookupDto>>(grades);
        foreach (var dto in dtos)
        {
            dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        }
        return dtos;
    }
}


