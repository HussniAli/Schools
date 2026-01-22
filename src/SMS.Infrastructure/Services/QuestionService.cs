using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Questions;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class QuestionService : IQuestionService
{
    private readonly ApplicationDbContext _context;
    private readonly ILanguageService _languageService;

    public QuestionService(ApplicationDbContext context, ILanguageService languageService)
    {
        _context = context;
        _languageService = languageService;
    }

    public async Task<PagedResult<QuestionListItemDto>> GetAllAsync(QuestionQueryParams queryParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Questions
            .Include(q => q.Lesson)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Course)
            .Include(q => q.QuestionOptions)
            .Where(q => !q.IsDeleted)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var searchTerm = queryParams.SearchTerm.ToLower();
            query = query.Where(q => 
                q.QuestionText.ToLower().Contains(searchTerm)
            );
        }

        if (queryParams.LessonId.HasValue)
        {
            query = query.Where(q => q.LessonId == queryParams.LessonId.Value);
        }

        if (queryParams.UnitId.HasValue)
        {
            query = query.Where(q => q.Lesson.UnitId == queryParams.UnitId.Value);
        }

        if (queryParams.CourseId.HasValue)
        {
            query = query.Where(q => q.Lesson.Unit.CourseId == queryParams.CourseId.Value);
        }

        if (queryParams.QuestionType.HasValue)
        {
            query = query.Where(q => q.QuestionType == (QuestionType)queryParams.QuestionType.Value);
        }

        if (queryParams.DifficultyLevel.HasValue)
        {
            query = query.Where(q => q.DifficultyLevel == (DifficultyLevel)queryParams.DifficultyLevel.Value);
        }

        if (queryParams.IsActive.HasValue)
        {
            query = query.Where(q => q.IsActive == queryParams.IsActive.Value);
        }

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = queryParams.SortBy?.ToLower() switch
        {
            "questiontext" => queryParams.SortOrder?.ToLower() == "asc" 
                ? query.OrderBy(q => q.QuestionText) 
                : query.OrderByDescending(q => q.QuestionText),
            "defaultmark" => queryParams.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(q => q.DefaultMark)
                : query.OrderByDescending(q => q.DefaultMark),
            "difficultylevel" => queryParams.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(q => q.DifficultyLevel)
                : query.OrderByDescending(q => q.DifficultyLevel),
            "questiontype" => queryParams.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(q => q.QuestionType)
                : query.OrderByDescending(q => q.QuestionType),
            _ => queryParams.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(q => q.CreatedAt)
                : query.OrderByDescending(q => q.CreatedAt)
        };

        // Apply pagination
        var questions = await query
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync(cancellationToken);

        var items = questions.Select(q => new QuestionListItemDto
        {
            Id = q.Id,
            LessonId = q.LessonId,
            LessonName = q.Lesson?.NameAr ?? string.Empty,
            LessonNameLocalized = _languageService.GetLocalizedName(q.Lesson?.NameAr, q.Lesson?.NameEn),
            QuestionText = q.QuestionText,
            QuestionType = (QuestionTypeDto)q.QuestionType,
            QuestionTypeName = GetQuestionTypeName(q.QuestionType),
            DefaultMark = q.DefaultMark,
            DifficultyLevel = (DifficultyLevelDto)q.DifficultyLevel,
            DifficultyLevelName = GetDifficultyLevelName(q.DifficultyLevel),
            IsActive = q.IsActive,
            OptionsCount = q.QuestionOptions.Count,
            CreatedAt = q.CreatedAt,
            CreatedBy = q.CreatedBy
        }).ToList();

        return new PagedResult<QuestionListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<QuestionDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions
            .Include(q => q.Lesson)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Course)
            .Include(q => q.QuestionOptions.OrderBy(o => o.Order))
            .FirstOrDefaultAsync(q => q.Id == id && !q.IsDeleted, cancellationToken);

        if (question == null)
            return null;

        return new QuestionDetailsDto
        {
            Id = question.Id,
            LessonId = question.LessonId,
            LessonName = question.Lesson?.NameAr ?? string.Empty,
            LessonNameLocalized = _languageService.GetLocalizedName(question.Lesson?.NameAr, question.Lesson?.NameEn),
            UnitId = question.Lesson?.UnitId ?? 0,
            UnitName = question.Lesson?.Unit?.NameAr ?? string.Empty,
            UnitNameLocalized = _languageService.GetLocalizedName(question.Lesson?.Unit?.NameAr, question.Lesson?.Unit?.NameEn),
            CourseId = question.Lesson?.Unit?.CourseId ?? 0,
            CourseName = question.Lesson?.Unit?.Course?.BookNameAr ?? string.Empty,
            CourseNameLocalized = _languageService.GetLocalizedName(question.Lesson?.Unit?.Course?.BookNameAr, question.Lesson?.Unit?.Course?.BookNameEn),
            QuestionText = question.QuestionText,
            QuestionType = (QuestionTypeDto)question.QuestionType,
            QuestionTypeName = GetQuestionTypeName(question.QuestionType),
            DefaultMark = question.DefaultMark,
            DifficultyLevel = (DifficultyLevelDto)question.DifficultyLevel,
            DifficultyLevelName = GetDifficultyLevelName(question.DifficultyLevel),
            IsActive = question.IsActive,
            Options = question.QuestionOptions.Select(o => new QuestionOptionDto
            {
                Id = o.Id,
                OptionText = o.OptionText,
                Order = o.Order,
                IsCorrect = o.IsCorrect
            }).ToList(),
            CreatedAt = question.CreatedAt,
            CreatedBy = question.CreatedBy,
            ModifiedAt = question.ModifiedAt,
            ModifiedBy = question.ModifiedBy
        };
    }

    public async Task<QuestionDetailsDto> CreateAsync(QuestionUpsertDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        // Validate
        await ValidateQuestionAsync(dto, cancellationToken);

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        
        try
        {
            // Create question
            var question = new Question
            {
                LessonId = dto.LessonId,
                QuestionText = dto.QuestionText,
                QuestionType = (QuestionType)dto.QuestionType,
                DefaultMark = dto.DefaultMark,
                DifficultyLevel = (DifficultyLevel)dto.DifficultyLevel,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync(cancellationToken);

            // Create question options (for MCQ and TrueFalse)
            if (dto.QuestionType == QuestionTypeDto.MCQ || dto.QuestionType == QuestionTypeDto.TrueFalse)
            {
                if (dto.Options == null || !dto.Options.Any())
                    throw new ArgumentException("MCQ and True/False questions must have at least one option");

                var options = dto.Options.Select((opt, index) => new QuestionOption
                {
                    QuestionId = question.Id,
                    OptionText = opt.OptionText,
                    Order = opt.Order > 0 ? opt.Order : index + 1,
                    IsCorrect = opt.IsCorrect,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                }).ToList();

                _context.QuestionOptions.AddRange(options);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            return (await GetByIdAsync(question.Id, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<QuestionDetailsDto> UpdateAsync(int id, QuestionUpsertDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        // Validate
        await ValidateQuestionAsync(dto, cancellationToken);

        var question = await _context.Questions
            .Include(q => q.QuestionOptions)
            .FirstOrDefaultAsync(q => q.Id == id && !q.IsDeleted, cancellationToken);

        if (question == null)
            throw new InvalidOperationException("Question not found");

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        
        try
        {
            // Update question properties
            question.LessonId = dto.LessonId;
            question.QuestionText = dto.QuestionText;
            question.QuestionType = (QuestionType)dto.QuestionType;
            question.DefaultMark = dto.DefaultMark;
            question.DifficultyLevel = (DifficultyLevel)dto.DifficultyLevel;
            question.IsActive = dto.IsActive;
            question.ModifiedAt = DateTime.UtcNow;
            question.ModifiedBy = modifiedBy;

            // Update options
            if (dto.QuestionType == QuestionTypeDto.MCQ || dto.QuestionType == QuestionTypeDto.TrueFalse)
            {
                if (dto.Options == null || !dto.Options.Any())
                    throw new ArgumentException("MCQ and True/False questions must have at least one option");

                // Remove old options
                _context.QuestionOptions.RemoveRange(question.QuestionOptions);

                // Add new/updated options
                var options = dto.Options.Select((opt, index) => new QuestionOption
                {
                    QuestionId = question.Id,
                    OptionText = opt.OptionText,
                    Order = opt.Order > 0 ? opt.Order : index + 1,
                    IsCorrect = opt.IsCorrect,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = modifiedBy
                }).ToList();

                _context.QuestionOptions.AddRange(options);
            }
            else
            {
                // Remove all options for Essay questions
                _context.QuestionOptions.RemoveRange(question.QuestionOptions);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return (await GetByIdAsync(question.Id, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions
            .FirstOrDefaultAsync(q => q.Id == id && !q.IsDeleted, cancellationToken);

        if (question == null)
            return false;

        // Check if question is used in any exams
        var isUsedInExams = await _context.ExamQuestions
            .AnyAsync(eq => eq.QuestionId == id && !eq.IsDeleted, cancellationToken);

        if (isUsedInExams)
            throw new InvalidOperationException("Cannot delete question that is used in exams. Remove it from exams first.");

        // Soft delete
        question.IsDeleted = true;
        question.DeletedAt = DateTime.UtcNow;
        question.DeletedBy = deletedBy;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<List<LessonLookupDto>> GetLessonLookupAsync(int? courseId = null, int? unitId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Lessons
            .Include(l => l.Unit)
                .ThenInclude(u => u.Course)
            .Where(l => !l.IsDeleted && l.IsActive)
            .AsQueryable();

        if (courseId.HasValue)
        {
            query = query.Where(l => l.Unit.CourseId == courseId.Value);
        }

        if (unitId.HasValue)
        {
            query = query.Where(l => l.UnitId == unitId.Value);
        }

        var lessons = await query
            .OrderBy(l => l.Unit.Course.BookNameAr)
            .ThenBy(l => l.Unit.Order)
            .ThenBy(l => l.Order)
            .Select(l => new LessonLookupDto
            {
                Id = l.Id,
                NameAr = l.NameAr,
                NameEn = l.NameEn,
                Name = string.Empty, // Will be set below
                UnitId = l.UnitId,
                UnitNameAr = l.Unit.NameAr,
                UnitNameEn = l.Unit.NameEn,
                UnitName = string.Empty, // Will be set below
                CourseId = l.Unit.CourseId,
                CourseNameAr = l.Unit.Course.BookNameAr,
                CourseNameEn = l.Unit.Course.BookNameEn,
                CourseName = string.Empty // Will be set below
            })
            .ToListAsync(cancellationToken);

        foreach (var lesson in lessons)
        {
            lesson.Name = _languageService.GetLocalizedName(lesson.NameAr, lesson.NameEn);
            lesson.UnitName = _languageService.GetLocalizedName(lesson.UnitNameAr, lesson.UnitNameEn);
            lesson.CourseName = _languageService.GetLocalizedName(lesson.CourseNameAr, lesson.CourseNameEn);
        }

        return lessons;
    }

    public async Task<List<QuestionListItemDto>> GetByLessonIdAsync(int lessonId, CancellationToken cancellationToken = default)
    {
        var questions = await _context.Questions
            .Include(q => q.Lesson)
            .Include(q => q.QuestionOptions)
            .Where(q => q.LessonId == lessonId && !q.IsDeleted)
            .OrderBy(q => q.CreatedAt)
            .ToListAsync(cancellationToken);

        return questions.Select(q => new QuestionListItemDto
        {
            Id = q.Id,
            LessonId = q.LessonId,
            LessonName = q.Lesson?.NameAr ?? string.Empty,
            LessonNameLocalized = _languageService.GetLocalizedName(q.Lesson?.NameAr, q.Lesson?.NameEn),
            QuestionText = q.QuestionText,
            QuestionType = (QuestionTypeDto)q.QuestionType,
            QuestionTypeName = GetQuestionTypeName(q.QuestionType),
            DefaultMark = q.DefaultMark,
            DifficultyLevel = (DifficultyLevelDto)q.DifficultyLevel,
            DifficultyLevelName = GetDifficultyLevelName(q.DifficultyLevel),
            IsActive = q.IsActive,
            OptionsCount = q.QuestionOptions.Count,
            CreatedAt = q.CreatedAt,
            CreatedBy = q.CreatedBy
        }).ToList();
    }

    #region Private Helper Methods

    private async Task ValidateQuestionAsync(QuestionUpsertDto dto, CancellationToken cancellationToken)
    {
        // Validate lesson exists
        var lessonExists = await _context.Lessons
            .AnyAsync(l => l.Id == dto.LessonId && !l.IsDeleted, cancellationToken);
        
        if (!lessonExists)
            throw new ArgumentException("Lesson not found");

        // Validate question text
        if (string.IsNullOrWhiteSpace(dto.QuestionText))
            throw new ArgumentException("Question text is required");

        if (dto.QuestionText.Length > 2000000) // Updated to match validator limit (2MB)
            throw new ArgumentException("Question text cannot exceed 2MB (approximately 2,000,000 characters)");

        // Validate default mark
        if (dto.DefaultMark <= 0)
            throw new ArgumentException("Default mark must be greater than 0");

        // Validate options for MCQ/TrueFalse
        if (dto.QuestionType == QuestionTypeDto.MCQ || dto.QuestionType == QuestionTypeDto.TrueFalse)
        {
            if (dto.Options == null || !dto.Options.Any())
                throw new ArgumentException("MCQ and True/False questions must have at least one option");

            var hasCorrectAnswer = dto.Options.Any(o => o.IsCorrect);
            if (!hasCorrectAnswer)
                throw new ArgumentException("At least one option must be marked as correct");

            if (dto.QuestionType == QuestionTypeDto.TrueFalse && dto.Options.Count != 2)
                throw new ArgumentException("True/False questions must have exactly 2 options");
        }
    }

    private static string GetQuestionTypeName(QuestionType type)
    {
        return type switch
        {
            QuestionType.MCQ => "Multiple Choice",
            QuestionType.TrueFalse => "True/False",
            QuestionType.Essay => "Essay",
            _ => "Unknown"
        };
    }

    private static string GetDifficultyLevelName(DifficultyLevel level)
    {
        return level switch
        {
            DifficultyLevel.Easy => "Easy",
            DifficultyLevel.Medium => "Medium",
            DifficultyLevel.Hard => "Hard",
            _ => "Unknown"
        };
    }

    #endregion
}
