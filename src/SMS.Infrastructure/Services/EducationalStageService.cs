using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.EducationalStages;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class EducationalStageService : IEducationalStageService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILanguageService _languageService;

    public EducationalStageService(ApplicationDbContext context, IMapper mapper, ILanguageService languageService)
    {
        _context = context;
        _mapper = mapper;
        _languageService = languageService;
    }

    public async Task<List<AcademicYearLookupDto>> GetAcademicYearLookupAsync(CancellationToken cancellationToken = default)
    {
        return await _context.AcademicYears
            .AsNoTracking()
            .OrderByDescending(x => x.IsCurrentYear)
            .ThenBy(x => x.StartDate)
            .Select(x => new AcademicYearLookupDto
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<EducationalStageLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        var stages = await _context.EducationalStages
            .AsNoTracking()
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.StageOrder)
            .Select(x => new EducationalStageLookupDto
            {
                Id = x.Id,
                NameAr = x.NameAr,
                NameEn = x.NameEn,
                StageOrder = x.StageOrder
            })
            .ToListAsync(cancellationToken);
        
        foreach (var stage in stages)
        {
            stage.Name = _languageService.GetLocalizedName(stage.NameAr, stage.NameEn);
        }
        
        return stages;
    }

    public async Task<PagedResult<EducationalStageListDto>> GetPagedAsync(EducationalStageListQuery query, CancellationToken cancellationToken = default)
    {
        var baseQuery = _context.EducationalStages
            .Include(x => x.AcademicYear)
            .Include(x => x.Grades)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var term = query.SearchTerm.Trim();
            baseQuery = baseQuery.Where(x => 
                x.NameAr.Contains(term) || 
                (x.NameEn != null && x.NameEn.Contains(term)));
        }

        if (query.AcademicYearId.HasValue)
        {
            baseQuery = baseQuery.Where(x => x.AcademicYearId == query.AcademicYearId.Value);
        }

        baseQuery = (query.SortBy?.ToLowerInvariant(), query.SortDir?.ToLowerInvariant()) switch
        {
            ("namear", "desc") => baseQuery.OrderByDescending(x => x.NameAr),
            ("namear", _) => baseQuery.OrderBy(x => x.NameAr),
            ("stageorder", "desc") => baseQuery.OrderByDescending(x => x.StageOrder),
            ("stageorder", _) => baseQuery.OrderBy(x => x.StageOrder),
            ("createdat", "desc") => baseQuery.OrderByDescending(x => x.CreatedAt),
            ("createdat", _) => baseQuery.OrderBy(x => x.CreatedAt),
            _ => baseQuery.OrderBy(x => x.StageOrder)
        };

        var totalCount = await baseQuery.CountAsync(cancellationToken);
        var items = await baseQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<EducationalStageListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new PagedResult<EducationalStageListDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<EducationalStageDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.EducationalStages
            .Include(x => x.AcademicYear)
            .Include(x => x.Grades)
            .Include(x => x.WorkingDays)
            .Include(x => x.Breaks)
            .Include(x => x.Timetable)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? null : _mapper.Map<EducationalStageDetailsDto>(entity);
    }

    public async Task<int> CreateAsync(EducationalStageUpsertDto dto, string userId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // Verify academic year exists
            var academicYear = await _context.AcademicYears
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == dto.AcademicYearId, cancellationToken)
                ?? throw new KeyNotFoundException("Academic year not found.");

            var entity = new EducationalStage
            {
                AcademicYearId = dto.AcademicYearId,
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                StageOrder = dto.StageOrder,
                DayStart = dto.DayStart,
                DayEnd = dto.DayEnd,
                PeriodCount = dto.PeriodCount,
                PeriodDurationMinutes = dto.PeriodDurationMinutes,
                IsActive = dto.IsActive,
                CreatedBy = userId
            };

            // Add grades
            foreach (var gradeNum in dto.GradeNumbers)
            {
                entity.Grades.Add(new EducationalStageGrade
                {
                    GradeNumber = gradeNum,
                    CreatedBy = userId
                });
            }

            // Add working days
            foreach (var dayOfWeek in dto.WorkingDays)
            {
                entity.WorkingDays.Add(new EducationalStageWorkingDay
                {
                    DayOfWeek = dayOfWeek,
                    CreatedBy = userId
                });
            }

            // Add breaks
            foreach (var breakDto in dto.Breaks.OrderBy(b => b.BreakNo))
            {
                entity.Breaks.Add(new EducationalStageBreak
                {
                    BreakNo = breakDto.BreakNo,
                    StartTime = breakDto.StartTime,
                    EndTime = breakDto.EndTime,
                    DurationMinutes = breakDto.DurationMinutes,
                    CreatedBy = userId
                });
            }

            _context.EducationalStages.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            // Generate timetable
            await GenerateTimetableInternalAsync(entity.Id, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return entity.Id;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task UpdateAsync(int id, EducationalStageUpsertDto dto, string userId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var entity = await _context.EducationalStages
                .Include(x => x.Grades)
                .Include(x => x.WorkingDays)
                .Include(x => x.Breaks)
                .Include(x => x.Timetable)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("Educational stage not found.");

            // Verify academic year exists
            var academicYearExists = await _context.AcademicYears
                .AsNoTracking()
                .AnyAsync(x => x.Id == dto.AcademicYearId, cancellationToken);

            if (!academicYearExists)
                throw new KeyNotFoundException("Academic year not found.");

            // Update main properties
            entity.AcademicYearId = dto.AcademicYearId;
            entity.NameAr = dto.NameAr;
            entity.NameEn = dto.NameEn;
            entity.StageOrder = dto.StageOrder;
            entity.DayStart = dto.DayStart;
            entity.DayEnd = dto.DayEnd;
            entity.PeriodCount = dto.PeriodCount;
            entity.PeriodDurationMinutes = dto.PeriodDurationMinutes;
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = userId;

            // Update grades
            var incomingGradeNums = dto.GradeNumbers.ToHashSet();
            var toRemoveGrades = entity.Grades.Where(g => !incomingGradeNums.Contains(g.GradeNumber)).ToList();
            _context.EducationalStageGrades.RemoveRange(toRemoveGrades);

            var existingGradeNums = entity.Grades.Select(g => g.GradeNumber).ToHashSet();
            foreach (var gradeNum in dto.GradeNumbers.Where(g => !existingGradeNums.Contains(g)))
            {
                entity.Grades.Add(new EducationalStageGrade
                {
                    GradeNumber = gradeNum,
                    CreatedBy = userId
                });
            }

            // Update working days
            var incomingDays = dto.WorkingDays.ToHashSet();
            var toRemoveDays = entity.WorkingDays.Where(w => !incomingDays.Contains(w.DayOfWeek)).ToList();
            _context.EducationalStageWorkingDays.RemoveRange(toRemoveDays);

            var existingDays = entity.WorkingDays.Select(w => w.DayOfWeek).ToHashSet();
            foreach (var dayOfWeek in dto.WorkingDays.Where(d => !existingDays.Contains(d)))
            {
                entity.WorkingDays.Add(new EducationalStageWorkingDay
                {
                    DayOfWeek = dayOfWeek,
                    CreatedBy = userId
                });
            }

            // Update breaks
            var incomingBreakNos = dto.Breaks.Select(b => b.BreakNo).ToHashSet();
            var toRemoveBreaks = entity.Breaks.Where(b => !incomingBreakNos.Contains(b.BreakNo)).ToList();
            _context.EducationalStageBreaks.RemoveRange(toRemoveBreaks);

            foreach (var breakDto in dto.Breaks)
            {
                var existingBreak = entity.Breaks.FirstOrDefault(b => b.BreakNo == breakDto.BreakNo);
                if (existingBreak != null)
                {
                    existingBreak.StartTime = breakDto.StartTime;
                    existingBreak.EndTime = breakDto.EndTime;
                    existingBreak.DurationMinutes = breakDto.DurationMinutes;
                    existingBreak.ModifiedBy = userId;
                }
                else
                {
                    entity.Breaks.Add(new EducationalStageBreak
                    {
                        BreakNo = breakDto.BreakNo,
                        StartTime = breakDto.StartTime,
                        EndTime = breakDto.EndTime,
                        DurationMinutes = breakDto.DurationMinutes,
                        CreatedBy = userId
                    });
                }
            }

            // Clear and regenerate timetable
            _context.EducationalStageTimetables.RemoveRange(entity.Timetable);
            await _context.SaveChangesAsync(cancellationToken);

            await GenerateTimetableInternalAsync(entity.Id, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task DeleteAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.EducationalStages
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new KeyNotFoundException("Educational stage not found.");

        entity.IsDeleted = true;
        entity.DeletedBy = userId;
        entity.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task GenerateTimetableAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await GenerateTimetableInternalAsync(id, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task GenerateTimetableInternalAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _context.EducationalStages
            .Include(x => x.WorkingDays)
            .Include(x => x.Breaks)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Educational stage not found.");

        // Clear existing timetable
        var existingTimetable = await _context.EducationalStageTimetables
            .Where(t => t.EducationalStageId == id)
            .ToListAsync(cancellationToken);
        _context.EducationalStageTimetables.RemoveRange(existingTimetable);

        var breaks = entity.Breaks.OrderBy(b => b.StartTime).ToList();
        var workingDays = entity.WorkingDays.Select(w => w.DayOfWeek).ToList();

        foreach (var dayOfWeek in workingDays)
        {
            var currentTime = entity.DayStart;
            var periodNo = 1;

            while (periodNo <= entity.PeriodCount && currentTime.AddMinutes(entity.PeriodDurationMinutes) <= entity.DayEnd)
            {
                var periodEnd = currentTime.AddMinutes(entity.PeriodDurationMinutes);

                // Check if this period overlaps with any break
                var overlapsBreak = breaks.Any(b => 
                    (currentTime >= b.StartTime && currentTime < b.EndTime) ||
                    (periodEnd > b.StartTime && periodEnd <= b.EndTime) ||
                    (currentTime <= b.StartTime && periodEnd >= b.EndTime));

                if (!overlapsBreak)
                {
                    _context.EducationalStageTimetables.Add(new EducationalStageTimetable
                    {
                        EducationalStageId = id,
                        DayOfWeek = dayOfWeek,
                        PeriodNo = periodNo,
                        FromTime = currentTime,
                        ToTime = periodEnd,
                        CreatedBy = entity.CreatedBy
                    });
                    periodNo++;
                }

                // Move to next period start time
                currentTime = periodEnd;

                // If we hit a break, skip it
                var nextBreak = breaks.FirstOrDefault(b => b.StartTime >= currentTime);
                if (nextBreak != null && currentTime < nextBreak.StartTime)
                {
                    currentTime = nextBreak.EndTime;
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<byte[]> ExportPdfAsync(int id, CancellationToken cancellationToken = default)
    {
        // TODO: Implement PDF export using QuestPDF
        // For now, return empty array
        await Task.CompletedTask;
        return Array.Empty<byte>();
    }

    public async Task<byte[]> ExportExcelAsync(int id, CancellationToken cancellationToken = default)
    {
        // TODO: Implement Excel export using ClosedXML
        // For now, return empty array
        await Task.CompletedTask;
        return Array.Empty<byte>();
    }
}
