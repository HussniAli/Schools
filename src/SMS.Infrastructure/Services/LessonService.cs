using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Lessons;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class LessonService : ILessonService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public LessonService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<LessonDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var lesson = await _context.Lessons
            .Where(l => l.Id == id && !l.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (lesson == null)
            return null;

        return _mapper.Map<LessonDto>(lesson);
    }

    public async Task<List<LessonDto>> GetByUnitIdAsync(int unitId, CancellationToken cancellationToken = default)
    {
        var lessons = await _context.Lessons
            .Where(l => l.UnitId == unitId && !l.IsDeleted)
            .OrderBy(l => l.Order)
            .ThenBy(l => l.NameAr)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<LessonDto>>(lessons);
    }

    public async Task<int> UpsertAsync(LessonUpsertDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        Lesson lesson;

        if (dto.Id.HasValue && dto.Id.Value > 0)
        {
            // Update existing
            lesson = await _context.Lessons
                .FirstOrDefaultAsync(l => l.Id == dto.Id.Value && !l.IsDeleted, cancellationToken);

            if (lesson == null)
                throw new InvalidOperationException("Lesson not found");

            lesson.NameAr = dto.NameAr;
            lesson.NameEn = dto.NameEn ?? string.Empty;
            lesson.Order = dto.Order;
            lesson.IsActive = dto.IsActive;
            lesson.ModifiedBy = createdBy;
            lesson.ModifiedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new
            lesson = _mapper.Map<Lesson>(dto);
            lesson.CreatedBy = createdBy;
            lesson.CreatedAt = DateTime.UtcNow;
            _context.Lessons.Add(lesson);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return lesson.Id;
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var lesson = await _context.Lessons
            .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted, cancellationToken);

        if (lesson == null)
            return false;

        lesson.IsDeleted = true;
        lesson.DeletedBy = deletedBy;
        lesson.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}