using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.AcademicStructure;
using SMS.Application.DTOs.Sections;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class SectionService : ISectionService
{
    private readonly ApplicationDbContext _context;
    private readonly ILanguageService _languageService;

    public SectionService(ApplicationDbContext context, ILanguageService languageService)
    {
        _context = context;
        _languageService = languageService;
    }

    public async Task<List<SectionDto>> GetByGradeIdAsync(int gradeId, CancellationToken cancellationToken = default)
    {
        var sections = await _context.Sections
            .Where(c => c.GradeId == gradeId && !c.IsDeleted)
            .OrderBy(c => c.NameAr)
            .ToListAsync(cancellationToken);

        return sections.Select(s => new SectionDto
        {
            Id = s.Id,
            GradeId = s.GradeId,
            NameAr = s.NameAr,
            NameEn = s.NameEn,
            Name = _languageService.GetLocalizedName(s.NameAr, s.NameEn),
            BuildingName = s.BuildingName,
            FloorNumber = s.FloorNumber,
            Capacity = s.MaxCapacity,
            IsActive = !s.IsDeleted
        }).ToList();
    }

    public async Task<SectionDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var section = await _context.Sections
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

        if (section == null)
            return null;

        return new SectionDto
        {
            Id = section.Id,
            GradeId = section.GradeId,
            NameAr = section.NameAr,
            NameEn = section.NameEn,
            Name = _languageService.GetLocalizedName(section.NameAr, section.NameEn),
            BuildingName = section.BuildingName,
            FloorNumber = section.FloorNumber,
            Capacity = section.MaxCapacity,
            IsActive = !section.IsDeleted
        };
    }

    public async Task<int> UpsertAsync(SectionUpsertDto dto, CancellationToken cancellationToken = default)
    {
        Section section;

        if (dto.Id.HasValue && dto.Id.Value > 0)
        {
            // Update existing
            section = await _context.Sections
                .FirstOrDefaultAsync(c => c.Id == dto.Id.Value && !c.IsDeleted, cancellationToken);

            if (section == null)
                throw new InvalidOperationException("Section not found");

            section.NameAr = dto.NameAr;
            section.NameEn = dto.NameEn ?? string.Empty;
            section.MaxCapacity = dto.Capacity;
            section.BuildingName = dto.BuildingName;
            section.FloorNumber = dto.FloorNumber;
            section.ModifiedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new
            section = new Section
            {
                GradeId = dto.GradeId,
                NameAr = dto.NameAr,
                NameEn = dto.NameEn ?? string.Empty,
                MaxCapacity = dto.Capacity,
                BuildingName = dto.BuildingName,
                FloorNumber = dto.FloorNumber,
                CreatedAt = DateTime.UtcNow
            };

            _context.Sections.Add(section);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return section.Id;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var section = await _context.Sections
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

        if (section == null)
            return false;

        section.IsDeleted = true;
        section.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<AcademicStructureTreeDto> GetByTeacherAndSemesterAsync(int teacherId, int semesterId, CancellationToken cancellationToken = default)
    {
        // Get all schedules for the teacher in the semester with related entities
        var scheduleData = await _context.Schedules
            .Where(s => s.TeacherId == teacherId && s.SemesterId == semesterId && !s.IsDeleted)
            .Include(s => s.Section)
                .ThenInclude(sec => sec!.Grade)
                    .ThenInclude(g => g!.Stage)
            .Where(s => s.Section != null && 
                       !s.Section.IsDeleted && 
                       s.Section.Grade != null && 
                       s.Section.Grade.Stage != null)
            .Select(s => new
            {
                Stage = s.Section!.Grade!.Stage!,
                Grade = s.Section.Grade,
                Section = s.Section
            })
            .Distinct()
            .ToListAsync(cancellationToken);

        // Group by stage, then grade, then section
        var stageGroups = scheduleData
            .GroupBy(x => new { x.Stage.Id, x.Stage.NameAr, x.Stage.NameEn, x.Stage.StageOrder, x.Stage.IsDeleted })
            .Select(stageGroup => new StageTreeItemDto
            {
                Id = stageGroup.Key.Id,
                NameAr = stageGroup.Key.NameAr,
                NameEn = stageGroup.Key.NameEn,
                Name = _languageService.GetLocalizedName(stageGroup.Key.NameAr, stageGroup.Key.NameEn),
                SortOrder = stageGroup.Key.StageOrder,
                IsActive = !stageGroup.Key.IsDeleted,
                Grades = stageGroup
                    .GroupBy(x => new { x.Grade.Id, x.Grade.StageId, x.Grade.NameAr, x.Grade.NameEn, x.Grade.SortOrder, x.Grade.IsDeleted })
                    .Select(gradeGroup => new GradeTreeItemDto
                    {
                        Id = gradeGroup.Key.Id,
                        StageId = gradeGroup.Key.StageId!.Value,
                        NameAr = gradeGroup.Key.NameAr,
                        NameEn = gradeGroup.Key.NameEn,
                        Name = _languageService.GetLocalizedName(gradeGroup.Key.NameAr, gradeGroup.Key.NameEn),
                        SortOrder = gradeGroup.Key.SortOrder,
                        IsActive = !gradeGroup.Key.IsDeleted,
                        Sections = gradeGroup
                            .Select(x => x.Section)
                            .Distinct()
                            .Select(section => new SectionTreeItemDto
                            {
                                Id = section.Id,
                                GradeId = section.GradeId,
                                NameAr = section.NameAr,
                                NameEn = section.NameEn,
                                Name = _languageService.GetLocalizedName(section.NameAr, section.NameEn),
                                IsActive = !section.IsDeleted
                            })
                            .OrderBy(s => s.NameAr)
                            .ToList()
                    })
                    .OrderBy(g => g.SortOrder)
                    .ToList()
            })
            .OrderBy(s => s.SortOrder)
            .ToList();

        return new AcademicStructureTreeDto
        {
            Stages = stageGroups
        };
    }
}
