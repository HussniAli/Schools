using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.AcademicYears;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class AcademicYearService : IAcademicYearService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public AcademicYearService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<AcademicYearListDto>> GetYearsAsync(AcademicYearListQuery query, CancellationToken cancellationToken = default)
    {
        var baseQuery = _context.AcademicYears
            .Include(x => x.Semesters)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var term = query.SearchTerm.Trim();
            baseQuery = baseQuery.Where(x => x.Name.Contains(term));
        }

        if (query.IsCurrentYear.HasValue)
        {
            baseQuery = baseQuery.Where(x => x.IsCurrentYear == query.IsCurrentYear.Value);
        }

        baseQuery = (query.SortBy, query.SortDir?.ToLowerInvariant()) switch
        {
            ("Name", "desc") => baseQuery.OrderByDescending(x => x.Name),
            ("Name", _) => baseQuery.OrderBy(x => x.Name),
            ("StartDate", "desc") => baseQuery.OrderByDescending(x => x.StartDate),
            ("StartDate", _) => baseQuery.OrderBy(x => x.StartDate),
            ("EndDate", "desc") => baseQuery.OrderByDescending(x => x.EndDate),
            ("EndDate", _) => baseQuery.OrderBy(x => x.EndDate),
            ("IsCurrentYear", "desc") => baseQuery.OrderByDescending(x => x.IsCurrentYear),
            ("IsCurrentYear", _) => baseQuery.OrderBy(x => x.IsCurrentYear),
            _ => baseQuery.OrderByDescending(x => x.IsCurrentYear).ThenBy(x => x.StartDate)
        };

        var totalCount = await baseQuery.CountAsync(cancellationToken);
        var items = await baseQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<AcademicYearListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new PagedResult<AcademicYearListDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<AcademicYearDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.AcademicYears
            .Include(x => x.Semesters)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? null : _mapper.Map<AcademicYearDetailsDto>(entity);
    }

    public async Task<int> AddEditAsync(AcademicYearAddEditDto dto, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        AcademicYear entity;

        if (!dto.Id.HasValue || dto.Id == 0)
        {
            entity = _mapper.Map<AcademicYear>(dto);
            entity.IsDeleted = false;
            _context.AcademicYears.Add(entity);
        }
        else
        {
            entity = await _context.AcademicYears
                .Include(x => x.Semesters)
                .FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Academic year not found.");

            entity.Name = dto.Name;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.IsCurrentYear = dto.IsCurrentYear;

            var incomingSemesters = dto.Semesters ?? new List<SemesterDto>();
            var incomingIds = incomingSemesters.Where(s => s.Id > 0).Select(s => s.Id).ToHashSet();

            var toRemove = entity.Semesters.Where(s => !incomingIds.Contains(s.Id)).ToList();
            _context.Semesters.RemoveRange(toRemove);

            foreach (var semDto in incomingSemesters)
            {
                if (semDto.Id > 0)
                {
                    var existing = entity.Semesters.First(s => s.Id == semDto.Id);
                    existing.Name = semDto.Name;
                    existing.StartDate = semDto.StartDate;
                    existing.EndDate = semDto.EndDate;
                }
                else
                {
                    entity.Semesters.Add(new Semester
                    {
                        Name = semDto.Name,
                        StartDate = semDto.StartDate,
                        EndDate = semDto.EndDate,
                        AcademicYearId = entity.Id
                    });
                }
            }
        }

        if (dto.IsCurrentYear)
        {
            await _context.AcademicYears
                .Where(x => x.Id != entity.Id && x.IsCurrentYear)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.IsCurrentYear, false), cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return entity.Id;
    }

    public async Task<List<LookupDto>> GetLookupAsync(string? searchTerm, int max = 50, CancellationToken cancellationToken = default)
    {
        var query = _context.AcademicYears.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(x => x.Name.Contains(term));
        }

        return await query
            .OrderByDescending(x => x.IsCurrentYear)
            .ThenBy(x => x.StartDate)
            .Take(max)
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToListAsync(cancellationToken);
    }
}
