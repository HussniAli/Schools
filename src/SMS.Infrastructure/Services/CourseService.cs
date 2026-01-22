using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Courses;
using SMS.Application.DTOs.Units;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILanguageService _languageService;

    public CourseService(ApplicationDbContext context, IMapper mapper, ILanguageService languageService)
    {
        _context = context;
        _mapper = mapper;
        _languageService = languageService;
    }

    public async Task<PagedResult<CourseListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Courses
            .Include(c => c.EducationalStage)
            .Include(c => c.Grade)
            .Include(c => c.Subject)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            query = query.Where(c =>
                c.BookNameAr.Contains(paginationParams.SearchTerm) ||
                c.BookNameEn.Contains(paginationParams.SearchTerm) ||
                c.Subject.NameAr.Contains(paginationParams.SearchTerm) ||
                c.Subject.NameEn.Contains(paginationParams.SearchTerm) ||
                c.Grade.NameAr.Contains(paginationParams.SearchTerm) ||
                c.Grade.NameEn.Contains(paginationParams.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.BookNameAr)
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var courseDtos = items.Select(c => new CourseListDto
        {
            Id = c.Id,
            EducationalStageId = c.EducationalStageId,
            EducationalStageName = c.EducationalStage?.NameAr ?? string.Empty,
            EducationalStageNameLocalized = _languageService.GetLocalizedName(c.EducationalStage?.NameAr, c.EducationalStage?.NameEn),
            GradeId = c.GradeId,
            GradeName = c.Grade?.NameAr ?? string.Empty,
            GradeNameLocalized = _languageService.GetLocalizedName(c.Grade?.NameAr, c.Grade?.NameEn),
            SubjectId = c.SubjectId,
            SubjectName = c.Subject?.NameAr ?? string.Empty,
            SubjectNameLocalized = _languageService.GetLocalizedName(c.Subject?.NameAr, c.Subject?.NameEn),
            BookNameAr = c.BookNameAr,
            BookNameEn = c.BookNameEn,
            BookNameLocalized = _languageService.GetLocalizedName(c.BookNameAr, c.BookNameEn),
            EvaluationSystem = c.EvaluationSystem,
            EvaluationSystemName = GetEvaluationSystemName(c.EvaluationSystem, false),
            EvaluationSystemNameLocalized = GetEvaluationSystemName(c.EvaluationSystem, _languageService.IsEnglish),
            BehavioralObjectives = c.BehavioralObjectives,
            BehavioralObjectivesName = GetBehavioralObjectivesName(c.BehavioralObjectives, false),
            BehavioralObjectivesNameLocalized = GetBehavioralObjectivesName(c.BehavioralObjectives, _languageService.IsEnglish),
            NumberOfSemesters = c.NumberOfSemesters,
            IsActive = c.IsActive
        }).ToList();

        return new PagedResult<CourseListDto>
        {
            Items = courseDtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<CourseListDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _context.Courses
            .Include(c => c.EducationalStage)
            .Include(c => c.Grade)
            .Include(c => c.Subject)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (course == null) return null;

        return new CourseListDto
        {
            Id = course.Id,
            EducationalStageId = course.EducationalStageId,
            EducationalStageName = course.EducationalStage?.NameAr ?? string.Empty,
            EducationalStageNameLocalized = _languageService.GetLocalizedName(course.EducationalStage?.NameAr, course.EducationalStage?.NameEn),
            GradeId = course.GradeId,
            GradeName = course.Grade?.NameAr ?? string.Empty,
            GradeNameLocalized = _languageService.GetLocalizedName(course.Grade?.NameAr, course.Grade?.NameEn),
            SubjectId = course.SubjectId,
            SubjectName = course.Subject?.NameAr ?? string.Empty,
            SubjectNameLocalized = _languageService.GetLocalizedName(course.Subject?.NameAr, course.Subject?.NameEn),
            BookNameAr = course.BookNameAr,
            BookNameEn = course.BookNameEn,
            BookNameLocalized = _languageService.GetLocalizedName(course.BookNameAr, course.BookNameEn),
            EvaluationSystem = course.EvaluationSystem,
            EvaluationSystemName = GetEvaluationSystemName(course.EvaluationSystem, false),
            EvaluationSystemNameLocalized = GetEvaluationSystemName(course.EvaluationSystem, _languageService.IsEnglish),
            BehavioralObjectives = course.BehavioralObjectives,
            BehavioralObjectivesName = GetBehavioralObjectivesName(course.BehavioralObjectives, false),
            BehavioralObjectivesNameLocalized = GetBehavioralObjectivesName(course.BehavioralObjectives, _languageService.IsEnglish),
            NumberOfSemesters = course.NumberOfSemesters,
            IsActive = course.IsActive
        };
    }

    public async Task<CourseDetailsDto?> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _context.Courses
            .Include(c => c.EducationalStage)
            .Include(c => c.Grade)
            .Include(c => c.Subject)
            .Include(c => c.Units.Where(u => !u.IsDeleted))
                .ThenInclude(u => u.Lessons.Where(l => !l.IsDeleted))
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (course == null) return null;

        var courseDto = new CourseDetailsDto
        {
            Id = course.Id,
            EducationalStageId = course.EducationalStageId,
            EducationalStageName = course.EducationalStage?.NameAr ?? string.Empty,
            EducationalStageNameLocalized = _languageService.GetLocalizedName(course.EducationalStage?.NameAr, course.EducationalStage?.NameEn),
            GradeId = course.GradeId,
            GradeName = course.Grade?.NameAr ?? string.Empty,
            GradeNameLocalized = _languageService.GetLocalizedName(course.Grade?.NameAr, course.Grade?.NameEn),
            SubjectId = course.SubjectId,
            SubjectName = course.Subject?.NameAr ?? string.Empty,
            SubjectNameLocalized = _languageService.GetLocalizedName(course.Subject?.NameAr, course.Subject?.NameEn),
            BookNameAr = course.BookNameAr,
            BookNameEn = course.BookNameEn,
            BookNameLocalized = _languageService.GetLocalizedName(course.BookNameAr, course.BookNameEn),
            EvaluationSystem = course.EvaluationSystem,
            EvaluationSystemName = GetEvaluationSystemName(course.EvaluationSystem, false),
            EvaluationSystemNameLocalized = GetEvaluationSystemName(course.EvaluationSystem, _languageService.IsEnglish),
            BehavioralObjectives = course.BehavioralObjectives,
            BehavioralObjectivesName = GetBehavioralObjectivesName(course.BehavioralObjectives, false),
            BehavioralObjectivesNameLocalized = GetBehavioralObjectivesName(course.BehavioralObjectives, _languageService.IsEnglish),
            NumberOfSemesters = course.NumberOfSemesters,
            IsActive = course.IsActive,
            Units = _mapper.Map<List<UnitDto>>(course.Units.OrderBy(u => u.Order).ThenBy(u => u.NameAr).ToList())
        };

        return courseDto;
    }

    public async Task<CourseListDto> CreateAsync(CreateCourseDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        var course = new Course
        {
            EducationalStageId = dto.EducationalStageId,
            GradeId = dto.GradeId,
            SubjectId = dto.SubjectId,
            BookNameAr = dto.BookNameAr,
            BookNameEn = dto.BookNameEn,
            EvaluationSystem = dto.EvaluationSystem,
            BehavioralObjectives = dto.BehavioralObjectives,
            NumberOfSemesters = dto.NumberOfSemesters,
            IsActive = dto.IsActive,
            CreatedBy = createdBy
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(course.Id, cancellationToken) ?? throw new InvalidOperationException("Failed to retrieve created course");
    }

    public async Task<CourseListDto> UpdateAsync(UpdateCourseDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == dto.Id, cancellationToken);

        if (course == null)
            throw new InvalidOperationException($"Course with id {dto.Id} not found");

        course.EducationalStageId = dto.EducationalStageId;
        course.GradeId = dto.GradeId;
        course.SubjectId = dto.SubjectId;
        course.BookNameAr = dto.BookNameAr;
        course.BookNameEn = dto.BookNameEn;
        course.EvaluationSystem = dto.EvaluationSystem;
        course.BehavioralObjectives = dto.BehavioralObjectives;
        course.NumberOfSemesters = dto.NumberOfSemesters;
        course.IsActive = dto.IsActive;
        course.ModifiedBy = modifiedBy;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(course.Id, cancellationToken) ?? throw new InvalidOperationException("Failed to retrieve updated course");
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (course == null) return false;

        course.IsDeleted = true;
        course.DeletedBy = deletedBy;
        course.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<CourseLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        var courses = await _context.Courses
            .Include(c => c.Subject)
            .Where(c => c.IsActive && !c.IsDeleted)
            .OrderBy(c => c.BookNameAr)
            .Select(c => new CourseLookupDto
            {
                Id = c.Id,
                BookNameAr = c.BookNameAr,
                BookNameEn = c.BookNameEn,
                SubjectName = c.Subject.NameAr
            })
            .ToListAsync(cancellationToken);

        foreach (var course in courses)
        {
            course.BookName = _languageService.GetLocalizedName(course.BookNameAr, course.BookNameEn);
        }
        return courses;
    }

    public async Task<List<CourseLookupDto>> GetLookupByGradeAsync(int gradeId, CancellationToken cancellationToken = default)
    {
        var courses = await _context.Courses
            .Include(c => c.Subject)
            .Where(c => c.IsActive && !c.IsDeleted && c.GradeId == gradeId)
            .OrderBy(c => c.BookNameAr)
            .Select(c => new CourseLookupDto
            {
                Id = c.Id,
                BookNameAr = c.BookNameAr,
                BookNameEn = c.BookNameEn,
                SubjectName = c.Subject.NameAr
            })
            .ToListAsync(cancellationToken);

        foreach (var course in courses)
        {
            course.BookName = _languageService.GetLocalizedName(course.BookNameAr, course.BookNameEn);
        }
        return courses;
    }

    private static string GetEvaluationSystemName(EvaluationSystem system, bool isEnglish)
    {
        if (isEnglish)
        {
            return system switch
            {
                EvaluationSystem.Percentage => "Percentage",
                EvaluationSystem.LetterGrade => "Letter Grade",
                EvaluationSystem.Points => "Points",
                _ => system.ToString()
            };
        }
        else
        {
            return system switch
            {
                EvaluationSystem.Percentage => "نسبة مئوية",
                EvaluationSystem.LetterGrade => "درجات حرفية",
                EvaluationSystem.Points => "نقاط",
                _ => system.ToString()
            };
        }
    }

    private static string GetBehavioralObjectivesName(BehavioralObjectives objectives, bool isEnglish)
    {
        if (isEnglish)
        {
            return objectives switch
            {
                BehavioralObjectives.Knowledge => "Knowledge",
                BehavioralObjectives.Understanding => "Understanding",
                BehavioralObjectives.Application => "Application",
                BehavioralObjectives.Analysis => "Analysis",
                BehavioralObjectives.Synthesis => "Synthesis",
                BehavioralObjectives.Evaluation => "Evaluation",
                _ => objectives.ToString()
            };
        }
        else
        {
            return objectives switch
            {
                BehavioralObjectives.Knowledge => "المعرفة",
                BehavioralObjectives.Understanding => "الفهم",
                BehavioralObjectives.Application => "التطبيق",
                BehavioralObjectives.Analysis => "التحليل",
                BehavioralObjectives.Synthesis => "التركيب",
                BehavioralObjectives.Evaluation => "التقويم",
                _ => objectives.ToString()
            };
        }
    }
}
