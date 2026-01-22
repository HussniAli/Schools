using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.AcademicStructure;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class AcademicStructureService : IAcademicStructureService
{
    private readonly ApplicationDbContext _context;
    private readonly ILanguageService _languageService;

    public AcademicStructureService(ApplicationDbContext context, ILanguageService languageService)
    {
        _context = context;
        _languageService = languageService;
    }

    public async Task<AcademicStructureTreeDto> GetTreeAsync(CancellationToken cancellationToken = default)
    {
        // Get all active educational stages with their grades and sections
        var stages = await _context.EducationalStages
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.StageOrder)
            .ToListAsync(cancellationToken);

        var result = new AcademicStructureTreeDto
        {
            Stages = new List<StageTreeItemDto>()
        };

        foreach (var stage in stages)
        {
            var stageDto = new StageTreeItemDto
            {
                Id = stage.Id,
                NameAr = stage.NameAr,
                NameEn = stage.NameEn,
                Name = _languageService.GetLocalizedName(stage.NameAr, stage.NameEn),
                SortOrder = stage.StageOrder,
                IsActive = stage.IsActive,
                Grades = new List<GradeTreeItemDto>()
            };

            // Get grades for this stage
            var grades = await _context.Grades
                .Where(g => g.StageId == stage.Id && !g.IsDeleted && g.IsActive)
                .OrderBy(g => g.SortOrder)
                .ThenBy(g => g.Level)
                .ToListAsync(cancellationToken);

            foreach (var grade in grades)
            {
                // Get sections (classes) for this grade
                var sections = await _context.Sections
                    .Where(c => c.GradeId == grade.Id && !c.IsDeleted)
                    .OrderBy(c => c.NameAr)
                    .ToListAsync(cancellationToken);

                var gradeDto = new GradeTreeItemDto
                {
                    Id = grade.Id,
                    StageId = stage.Id,
                    NameAr = grade.NameAr,
                    NameEn = grade.NameEn,
                    Name = _languageService.GetLocalizedName(grade.NameAr, grade.NameEn),
                    SortOrder = grade.SortOrder > 0 ? grade.SortOrder : grade.Level,
                    IsActive = grade.IsActive && !grade.IsDeleted,
                    Sections = sections.Select(s => new SectionTreeItemDto
                    {
                        Id = s.Id,
                        GradeId = s.GradeId,
                        NameAr = s.NameAr,
                        NameEn = s.NameEn,
                        Name = _languageService.GetLocalizedName(s.NameAr, s.NameEn),
                        IsActive = !s.IsDeleted
                    }).ToList()
                };

                stageDto.Grades.Add(gradeDto);
            }

            result.Stages.Add(stageDto);
        }

        return result;
    }
}
