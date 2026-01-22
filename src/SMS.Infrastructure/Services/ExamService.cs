using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Exams;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class ExamService : IExamService
{
    private readonly ApplicationDbContext _context;
    private readonly ILanguageService _languageService;

    public ExamService(ApplicationDbContext context, ILanguageService languageService)
    {
        _context = context;
        _languageService = languageService;
    }

    public async Task<PagedResult<ExamListItemDto>> GetAllAsync(ExamQueryParams queryParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Exams
            .Include(e => e.Course)
            .Include(e => e.AcademicYear)
            .Include(e => e.Semester)
            .Include(e => e.ExamSections)
                .ThenInclude(es => es.Section)
            .Where(e => !e.IsDeleted)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var searchTerm = queryParams.SearchTerm.ToLower();
            query = query.Where(e => 
                e.Title.ToLower().Contains(searchTerm) ||
                (e.Description != null && e.Description.ToLower().Contains(searchTerm))
            );
        }

        if (queryParams.CourseId.HasValue)
        {
            query = query.Where(e => e.CourseId == queryParams.CourseId.Value);
        }

        if (queryParams.AcademicYearId.HasValue)
        {
            query = query.Where(e => e.AcademicYearId == queryParams.AcademicYearId.Value);
        }

        if (queryParams.SemesterId.HasValue)
        {
            query = query.Where(e => e.SemesterId == queryParams.SemesterId.Value);
        }

        if (queryParams.GradeId.HasValue)
        {
            query = query.Where(e => e.ExamSections.Any(es => es.Section.GradeId == queryParams.GradeId.Value));
        }

        if (queryParams.SectionId.HasValue)
        {
            query = query.Where(e => e.ExamSections.Any(es => es.SectionId == queryParams.SectionId.Value));
        }

        if (queryParams.IsPublished.HasValue)
        {
            query = query.Where(e => e.IsPublished == queryParams.IsPublished.Value);
        }

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = queryParams.SortBy?.ToLower() switch
        {
            "title" => queryParams.SortOrder?.ToLower() == "asc" 
                ? query.OrderBy(e => e.Title) 
                : query.OrderByDescending(e => e.Title),
            "coursename" => queryParams.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(e => e.Course.BookNameAr)
                : query.OrderByDescending(e => e.Course.BookNameAr),
            "createdat" => queryParams.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(e => e.CreatedAt)
                : query.OrderByDescending(e => e.CreatedAt),
            _ => queryParams.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(e => e.StartDate)
                : query.OrderByDescending(e => e.StartDate)
        };

        // Apply pagination - materialize first to access navigation properties
        var exams = await query
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync(cancellationToken);

        var items = exams.Select(e => new ExamListItemDto
        {
            Id = e.Id,
            Title = e.Title,
            ExamType = e.ExamType,
            Description = e.Description,
            CourseId = e.CourseId,
            CourseName = e.Course?.BookNameAr ?? string.Empty,
            CourseNameLocalized = _languageService.GetLocalizedName(e.Course?.BookNameAr, e.Course?.BookNameEn),
            AcademicYearId = e.AcademicYearId,
            AcademicYearName = e.AcademicYear?.Name ?? string.Empty,
            SemesterId = e.SemesterId,
            SemesterName = e.Semester?.Name ?? string.Empty,
            DurationMinutes = e.DurationMinutes,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            IsPublished = e.IsPublished,
            SectionNames = e.ExamSections.Select(es => es.Section?.NameAr ?? string.Empty).ToList(),
            SectionNamesLocalized = e.ExamSections.Select(es => 
                _languageService.GetLocalizedName(es.Section?.NameAr, es.Section?.NameEn)).ToList(),
            CreatedAt = e.CreatedAt,
            CreatedBy = e.CreatedBy
        }).ToList();

        return new PagedResult<ExamListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<ExamDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .Include(e => e.Course)
            .Include(e => e.AcademicYear)
            .Include(e => e.Semester)
            .Include(e => e.ExamSections)
                .ThenInclude(es => es.Section)
                    .ThenInclude(s => s.Grade)
            .Include(e => e.ExamLessons)
                .ThenInclude(el => el.Lesson)
                    .ThenInclude(l => l.Unit)
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted, cancellationToken);

        if (exam == null)
            return null;

        var sections = exam.ExamSections.Select(es => new ExamSectionDto
        {
            SectionId = es.SectionId,
            SectionNameAr = es.Section?.NameAr ?? string.Empty,
            SectionNameEn = es.Section?.NameEn,
            SectionName = _languageService.GetLocalizedName(es.Section?.NameAr, es.Section?.NameEn),
            GradeId = es.Section?.GradeId ?? 0,
            GradeNameAr = es.Section?.Grade?.NameAr ?? string.Empty,
            GradeNameEn = es.Section?.Grade?.NameEn,
            GradeName = _languageService.GetLocalizedName(es.Section?.Grade?.NameAr, es.Section?.Grade?.NameEn)
        }).ToList();

        var lessons = exam.ExamLessons.Select(el => new ExamLessonDto
        {
            LessonId = el.LessonId,
            LessonNameAr = el.Lesson?.NameAr ?? string.Empty,
            LessonNameEn = el.Lesson?.NameEn,
            LessonName = _languageService.GetLocalizedName(el.Lesson?.NameAr, el.Lesson?.NameEn),
            UnitId = el.Lesson?.UnitId ?? 0,
            UnitNameAr = el.Lesson?.Unit?.NameAr ?? string.Empty,
            UnitNameEn = el.Lesson?.Unit?.NameEn,
            UnitName = _languageService.GetLocalizedName(el.Lesson?.Unit?.NameAr, el.Lesson?.Unit?.NameEn),
            Order = el.Lesson?.Order ?? 0
        }).ToList();

        return new ExamDetailsDto
        {
            Id = exam.Id,
            CourseId = exam.CourseId,
            CourseName = exam.Course?.BookNameAr ?? string.Empty,
            CourseNameLocalized = _languageService.GetLocalizedName(exam.Course?.BookNameAr, exam.Course?.BookNameEn),
            AcademicYearId = exam.AcademicYearId,
            AcademicYearName = exam.AcademicYear?.Name ?? string.Empty,
            SemesterId = exam.SemesterId,
            SemesterName = exam.Semester?.Name ?? string.Empty,
            Title = exam.Title,
            ExamType = exam.ExamType,
            Description = exam.Description,
            DurationMinutes = exam.DurationMinutes,
            StartDate = exam.StartDate,
            EndDate = exam.EndDate,
            IsPublished = exam.IsPublished,
            SectionIds = exam.ExamSections.Select(es => es.SectionId).ToList(),
            Sections = sections,
            LessonIds = exam.ExamLessons.Select(el => el.LessonId).ToList(),
            Lessons = lessons,
            CreatedAt = exam.CreatedAt,
            CreatedBy = exam.CreatedBy,
            ModifiedAt = exam.ModifiedAt,
            ModifiedBy = exam.ModifiedBy
        };
    }

    public async Task<ExamDetailsDto> CreateAsync(ExamUpsertDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        // Validate
        await ValidateExamAsync(dto, cancellationToken);

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        
        try
        {
            // Create exam
            var exam = new Exam
            {
                CourseId = dto.CourseId,
                AcademicYearId = dto.AcademicYearId,
                SemesterId = dto.SemesterId,
                Title = dto.Title,
                ExamType = dto.ExamType,
                Description = dto.Description,
                DurationMinutes = dto.DurationMinutes,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsPublished = false,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync(cancellationToken);

            // Create exam sections
            var examSections = dto.SectionIds.Select(sectionId => new ExamSection
            {
                ExamId = exam.Id,
                SectionId = sectionId
            }).ToList();

            _context.ExamSections.AddRange(examSections);

            // Create exam lessons
            if (dto.LessonIds != null && dto.LessonIds.Any())
            {
                var examLessons = dto.LessonIds.Select(lessonId => new ExamLesson
                {
                    ExamId = exam.Id,
                    LessonId = lessonId
                }).ToList();

                _context.ExamLessons.AddRange(examLessons);
            }

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return (await GetByIdAsync(exam.Id, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<ExamDetailsDto> UpdateAsync(int id, ExamUpsertDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        // Validate
        await ValidateExamAsync(dto, cancellationToken);

        var exam = await _context.Exams
            .Include(e => e.ExamSections)
            .Include(e => e.ExamLessons)
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted, cancellationToken);

        if (exam == null)
            throw new InvalidOperationException("Exam not found");

        if (exam.IsPublished)
            throw new InvalidOperationException("Cannot update a published exam");

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        
        try
        {
            // Update exam properties
            exam.CourseId = dto.CourseId;
            exam.AcademicYearId = dto.AcademicYearId;
            exam.SemesterId = dto.SemesterId;
            exam.Title = dto.Title;
            exam.ExamType = dto.ExamType;
            exam.Description = dto.Description;
            exam.DurationMinutes = dto.DurationMinutes;
            exam.StartDate = dto.StartDate;
            exam.EndDate = dto.EndDate;
            exam.ModifiedAt = DateTime.UtcNow;
            exam.ModifiedBy = modifiedBy;

            // Remove old exam sections
            _context.ExamSections.RemoveRange(exam.ExamSections);

            // Add new exam sections
            var newExamSections = dto.SectionIds.Select(sectionId => new ExamSection
            {
                ExamId = exam.Id,
                SectionId = sectionId
            }).ToList();

            _context.ExamSections.AddRange(newExamSections);

            // Remove old exam lessons
            _context.ExamLessons.RemoveRange(exam.ExamLessons);

            // Add new exam lessons
            if (dto.LessonIds != null && dto.LessonIds.Any())
            {
                var newExamLessons = dto.LessonIds.Select(lessonId => new ExamLesson
                {
                    ExamId = exam.Id,
                    LessonId = lessonId
                }).ToList();

                _context.ExamLessons.AddRange(newExamLessons);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return (await GetByIdAsync(exam.Id, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> PublishAsync(int id, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .Include(e => e.ExamSections)
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted, cancellationToken);

        if (exam == null)
            return false;

        if (exam.IsPublished)
            throw new InvalidOperationException("Exam is already published");

        // Validation before publishing
        if (exam.StartDate < DateTime.UtcNow)
            throw new InvalidOperationException("Cannot publish an exam with a past start date");

        if (!exam.ExamSections.Any())
            throw new InvalidOperationException("Cannot publish an exam without sections");

        exam.IsPublished = true;
        exam.ModifiedAt = DateTime.UtcNow;
        exam.ModifiedBy = modifiedBy;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted, cancellationToken);

        if (exam == null)
            return false;

        // Soft delete
        exam.IsDeleted = true;
        exam.DeletedAt = DateTime.UtcNow;
        exam.DeletedBy = deletedBy;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<List<SectionLookupDto>> GetSectionLookupAsync(int? gradeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Sections
            .Include(s => s.Grade)
            .Where(s => !s.IsDeleted)
            .AsQueryable();

        if (gradeId.HasValue)
        {
            query = query.Where(s => s.GradeId == gradeId.Value);
        }

        var sections = await query
            .OrderBy(s => s.Grade.NameAr)
            .ThenBy(s => s.NameAr)
            .Select(s => new SectionLookupDto
            {
                Id = s.Id,
                NameAr = s.NameAr,
                NameEn = s.NameEn,
                GradeId = s.GradeId,
                GradeNameAr = s.Grade.NameAr,
                GradeNameEn = s.Grade.NameEn
            })
            .ToListAsync(cancellationToken);

        foreach (var section in sections)
        {
            section.Name = _languageService.GetLocalizedName(section.NameAr, section.NameEn);
            section.GradeName = _languageService.GetLocalizedName(section.GradeNameAr, section.GradeNameEn);
        }

        return sections;
    }

    #region Exam Results (existing functionality)
    
    public async Task<List<ExamResultDto>> GetExamResultsAsync(int examId, CancellationToken cancellationToken = default)
    {
        var results = await _context.ExamResults
            .Include(r => r.Exam)
            .Include(r => r.Student)
                .ThenInclude(s => s.User)
            .Where(r => r.ExamId == examId && !r.IsDeleted)
            .Select(r => new ExamResultDto
            {
                Id = r.Id,
                ExamId = r.ExamId,
                ExamTitle = r.Exam.Title,
                StudentId = r.StudentId,
                StudentName = r.Student.User.FullName,
                Score = r.Score,
                Grade = r.Grade,
                Notes = r.Notes,
                RecordedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return results;
    }

    public async Task<List<ExamResultDto>> GetStudentResultsAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var results = await _context.ExamResults
            .Include(r => r.Exam)
            .Include(r => r.Student)
                .ThenInclude(s => s.User)
            .Where(r => r.StudentId == studentId && !r.IsDeleted)
            .Select(r => new ExamResultDto
            {
                Id = r.Id,
                ExamId = r.ExamId,
                ExamTitle = r.Exam.Title,
                StudentId = r.StudentId,
                StudentName = r.Student.User.FullName,
                Score = r.Score,
                Grade = r.Grade,
                Notes = r.Notes,
                RecordedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return results;
    }

    public async Task<ExamResultDto> RecordResultAsync(CreateExamResultDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        var examResult = new ExamResult
        {
            ExamId = dto.ExamId,
            StudentId = dto.StudentId,
            Score = dto.Score,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _context.ExamResults.Add(examResult);
        await _context.SaveChangesAsync(cancellationToken);

        var result = await _context.ExamResults
            .Include(r => r.Exam)
            .Include(r => r.Student)
                .ThenInclude(s => s.User)
            .FirstOrDefaultAsync(r => r.Id == examResult.Id, cancellationToken);

        return new ExamResultDto
        {
            Id = result!.Id,
            ExamId = result.ExamId,
            ExamTitle = result.Exam.Title,
            StudentId = result.StudentId,
            StudentName = result.Student.User.FullName,
            Score = result.Score,
            Grade = result.Grade,
            Notes = result.Notes,
            RecordedAt = result.CreatedAt
        };
    }
    
    #endregion

    #region Private Helper Methods

    private async Task ValidateExamAsync(ExamUpsertDto dto, CancellationToken cancellationToken)
    {
        // Validate dates
        if (dto.StartDate >= dto.EndDate)
            throw new ArgumentException("Start date must be before end date");

        // Validate duration
        if (dto.DurationMinutes <= 0)
            throw new ArgumentException("Duration must be greater than 0");

        // Validate course exists
        var courseExists = await _context.Courses
            .AnyAsync(c => c.Id == dto.CourseId && !c.IsDeleted, cancellationToken);
        
        if (!courseExists)
            throw new ArgumentException("Course not found");

        // Validate sections
        if (dto.SectionIds == null || !dto.SectionIds.Any())
            throw new ArgumentException("At least one section must be selected");

        // Validate all section IDs exist
        var validSectionIds = await _context.Sections
            .Where(s => dto.SectionIds.Contains(s.Id) && !s.IsDeleted)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        if (validSectionIds.Count != dto.SectionIds.Count)
            throw new ArgumentException("One or more section IDs are invalid");
    }

    #endregion
}
