using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Units;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class UnitService : IUnitService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UnitService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UnitDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var unit = await _context.Units
            .Include(u => u.Lessons.Where(l => !l.IsDeleted))
            .Where(u => u.Id == id && !u.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (unit == null)
            return null;

        return _mapper.Map<UnitDto>(unit);
    }

    public async Task<List<UnitDto>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
    {
        var units = await _context.Units
            .Include(u => u.Lessons.Where(l => !l.IsDeleted))
            .Where(u => u.CourseId == courseId && !u.IsDeleted)
            .OrderBy(u => u.Order)
            .ThenBy(u => u.NameAr)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<UnitDto>>(units);
    }

    public async Task<int> UpsertAsync(UnitUpsertDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        Unit unit;

        if (dto.Id.HasValue && dto.Id.Value > 0)
        {
            // Update existing
            unit = await _context.Units
                .FirstOrDefaultAsync(u => u.Id == dto.Id.Value && !u.IsDeleted, cancellationToken);

            if (unit == null)
                throw new InvalidOperationException("Unit not found");

            unit.NameAr = dto.NameAr;
            unit.NameEn = dto.NameEn ?? string.Empty;
            unit.Order = dto.Order;
            unit.IsActive = dto.IsActive;
            unit.ModifiedBy = createdBy;
            unit.ModifiedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new
            unit = _mapper.Map<Unit>(dto);
            unit.CreatedBy = createdBy;
            unit.CreatedAt = DateTime.UtcNow;
            _context.Units.Add(unit);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return unit.Id;
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var unit = await _context.Units
            .Include(u => u.Lessons)
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);

        if (unit == null)
            return false;

        // Check if unit has lessons
        if (unit.Lessons.Any(l => !l.IsDeleted))
        {
            throw new InvalidOperationException("Cannot delete unit because it has lessons");
        }

        unit.IsDeleted = true;
        unit.DeletedBy = deletedBy;
        unit.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}