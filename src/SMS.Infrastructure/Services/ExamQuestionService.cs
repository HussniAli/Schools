using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Questions;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class ExamQuestionService : IExamQuestionService
{
    private readonly ApplicationDbContext _context;
    private readonly ILanguageService _languageService;

    public ExamQuestionService(ApplicationDbContext context, ILanguageService languageService)
    {
        _context = context;
        _languageService = languageService;
    }

    public async Task<ExamQuestionsListDto> GetExamQuestionsAsync(int examId, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .FirstOrDefaultAsync(e => e.Id == examId && !e.IsDeleted, cancellationToken);

        if (exam == null)
            throw new InvalidOperationException("Exam not found");

        var examQuestions = await _context.ExamQuestions
            .Include(eq => eq.Question)
                .ThenInclude(q => q.Lesson)
                    .ThenInclude(l => l.Unit)
            .Include(eq => eq.Question)
                .ThenInclude(q => q.QuestionOptions.OrderBy(o => o.Order))
            .Where(eq => eq.ExamId == examId && !eq.IsDeleted)
            .OrderBy(eq => eq.QuestionOrder)
            .ToListAsync(cancellationToken);

        var totalMark = examQuestions.Sum(eq => eq.QuestionMark);

        return new ExamQuestionsListDto
        {
            ExamId = examId,
            ExamTitle = exam.Title,
            TotalMark = totalMark,
            QuestionsCount = examQuestions.Count,
            Questions = examQuestions.Select(eq => new ExamQuestionDto
            {
                Id = eq.Id,
                ExamId = eq.ExamId,
                QuestionId = eq.QuestionId,
                QuestionText = eq.Question.QuestionText,
                QuestionType = (QuestionTypeDto)eq.Question.QuestionType,
                QuestionTypeName = GetQuestionTypeName(eq.Question.QuestionType),
                QuestionMark = eq.QuestionMark,
                DefaultMark = eq.Question.DefaultMark,
                QuestionOrder = eq.QuestionOrder,
                IsRequired = eq.IsRequired,
                DifficultyLevel = (DifficultyLevelDto)eq.Question.DifficultyLevel,
                DifficultyLevelName = GetDifficultyLevelName(eq.Question.DifficultyLevel),
                LessonId = eq.Question.LessonId,
                LessonName = eq.Question.Lesson?.NameAr ?? string.Empty,
                LessonNameLocalized = _languageService.GetLocalizedName(eq.Question.Lesson?.NameAr, eq.Question.Lesson?.NameEn),
                Options = eq.Question.QuestionOptions.Select(o => new QuestionOptionDto
                {
                    Id = o.Id,
                    OptionText = o.OptionText,
                    Order = o.Order,
                    IsCorrect = o.IsCorrect
                }).ToList()
            }).ToList()
        };
    }

    public async Task<List<AvailableQuestionDto>> GetAvailableQuestionsAsync(int examId, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .Include(e => e.Course)
            .Include(e => e.ExamLessons)
            .FirstOrDefaultAsync(e => e.Id == examId && !e.IsDeleted, cancellationToken);

        if (exam == null)
            throw new InvalidOperationException("Exam not found");

        // Get lesson IDs from exam's selected lessons
        var examLessonIds = exam.ExamLessons.Select(el => el.LessonId).ToList();

        // Build query - filter by exam's lessons if any are selected, otherwise by course
        var query = _context.Questions
            .Include(q => q.Lesson)
                .ThenInclude(l => l.Unit)
            .Include(q => q.QuestionOptions)
            .Include(q => q.ExamQuestions.Where(eq => eq.ExamId == examId && !eq.IsDeleted))
            .Where(q => !q.IsDeleted && q.IsActive);

        if (examLessonIds.Any())
        {
            // Filter by exam's selected lessons
            query = query.Where(q => examLessonIds.Contains(q.LessonId));
        }
        else
        {
            // Fallback: filter by course if no lessons are selected
            query = query.Where(q => q.Lesson.Unit.CourseId == exam.CourseId);
        }

        var questions = await query
            .OrderBy(q => q.Lesson.Unit.Order)
            .ThenBy(q => q.Lesson.Order)
            .ThenBy(q => q.CreatedAt)
            .ToListAsync(cancellationToken);

        return questions.Select(q => new AvailableQuestionDto
        {
            Id = q.Id,
            QuestionText = q.QuestionText,
            QuestionType = (QuestionTypeDto)q.QuestionType,
            QuestionTypeName = GetQuestionTypeName(q.QuestionType),
            DefaultMark = q.DefaultMark,
            DifficultyLevel = (DifficultyLevelDto)q.DifficultyLevel,
            DifficultyLevelName = GetDifficultyLevelName(q.DifficultyLevel),
            LessonId = q.LessonId,
            LessonName = q.Lesson?.NameAr ?? string.Empty,
            LessonNameLocalized = _languageService.GetLocalizedName(q.Lesson?.NameAr, q.Lesson?.NameEn),
            UnitId = q.Lesson?.UnitId ?? 0,
            UnitName = q.Lesson?.Unit?.NameAr ?? string.Empty,
            UnitNameLocalized = _languageService.GetLocalizedName(q.Lesson?.Unit?.NameAr, q.Lesson?.Unit?.NameEn),
            IsActive = q.IsActive,
            IsAlreadyInExam = q.ExamQuestions.Any(eq => eq.ExamId == examId && !eq.IsDeleted),
            ExamQuestionId = q.ExamQuestions.FirstOrDefault(eq => eq.ExamId == examId && !eq.IsDeleted)?.Id
        }).ToList();
    }

    public async Task<ExamQuestionsListDto> AddQuestionsToExamAsync(AddExamQuestionsDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .Include(e => e.Course)
            .Include(e => e.ExamLessons)
            .FirstOrDefaultAsync(e => e.Id == dto.ExamId && !e.IsDeleted, cancellationToken);

        if (exam == null)
            throw new InvalidOperationException("Exam not found");

        if (exam.IsPublished)
            throw new InvalidOperationException("Cannot modify questions of a published exam");

        // Get lesson IDs from exam's selected lessons
        var examLessonIds = exam.ExamLessons.Select(el => el.LessonId).ToList();

        // Validate all questions belong to the exam's selected lessons (or course if no lessons selected)
        var questionIds = dto.Questions.Select(q => q.QuestionId).ToList();
        var questions = await _context.Questions
            .Include(q => q.Lesson)
                .ThenInclude(l => l.Unit)
            .Where(q => questionIds.Contains(q.Id) && !q.IsDeleted)
            .ToListAsync(cancellationToken);

        List<Question> invalidQuestions;
        if (examLessonIds.Any())
        {
            // Validate questions belong to exam's selected lessons
            invalidQuestions = questions.Where(q => !examLessonIds.Contains(q.LessonId)).ToList();
            if (invalidQuestions.Any())
            {
                var invalidLessonNames = invalidQuestions
                    .Select(q => q.Lesson?.NameAr ?? "Unknown")
                    .Distinct()
                    .Take(3);
                throw new ArgumentException($"Questions must belong to the exam's selected lessons. Invalid lessons: {string.Join(", ", invalidLessonNames)}");
            }
        }
        else
        {
            // Fallback: validate questions belong to the same course as the exam
            invalidQuestions = questions.Where(q => q.Lesson.Unit.CourseId != exam.CourseId).ToList();
            if (invalidQuestions.Any())
                throw new ArgumentException($"Questions from different courses cannot be added to this exam. Exam course: {exam.CourseId}");
        }

        // Get current max order
        var currentMaxOrder = await _context.ExamQuestions
            .Where(eq => eq.ExamId == dto.ExamId && !eq.IsDeleted)
            .Select(eq => (int?)eq.QuestionOrder)
            .MaxAsync(cancellationToken) ?? 0;

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var examQuestions = new List<ExamQuestion>();
            var order = currentMaxOrder;

            foreach (var questionItem in dto.Questions.OrderBy(q => q.QuestionOrder))
            {
                // Check if question already exists in exam
                var existing = await _context.ExamQuestions
                    .FirstOrDefaultAsync(eq => eq.ExamId == dto.ExamId && 
                                             eq.QuestionId == questionItem.QuestionId && 
                                             !eq.IsDeleted, cancellationToken);

                if (existing != null)
                    continue; // Skip if already exists

                order++;
                var examQuestion = new ExamQuestion
                {
                    ExamId = dto.ExamId,
                    QuestionId = questionItem.QuestionId,
                    QuestionMark = questionItem.QuestionMark > 0 ? questionItem.QuestionMark : questions.First(q => q.Id == questionItem.QuestionId).DefaultMark,
                    QuestionOrder = questionItem.QuestionOrder > 0 ? questionItem.QuestionOrder : order,
                    IsRequired = questionItem.IsRequired,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                };

                examQuestions.Add(examQuestion);
            }

            _context.ExamQuestions.AddRange(examQuestions);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetExamQuestionsAsync(dto.ExamId, cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<ExamQuestionDto> UpdateExamQuestionAsync(int examQuestionId, UpdateExamQuestionDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var examQuestion = await _context.ExamQuestions
            .Include(eq => eq.Exam)
            .Include(eq => eq.Question)
                .ThenInclude(q => q.Lesson)
            .Include(eq => eq.Question)
                .ThenInclude(q => q.QuestionOptions.OrderBy(o => o.Order))
            .FirstOrDefaultAsync(eq => eq.Id == examQuestionId && !eq.IsDeleted, cancellationToken);

        if (examQuestion == null)
            throw new InvalidOperationException("Exam question not found");

        if (examQuestion.Exam.IsPublished)
            throw new InvalidOperationException("Cannot modify questions of a published exam");

        examQuestion.QuestionMark = dto.QuestionMark;
        examQuestion.QuestionOrder = dto.QuestionOrder;
        examQuestion.IsRequired = dto.IsRequired;
        examQuestion.ModifiedAt = DateTime.UtcNow;
        examQuestion.ModifiedBy = modifiedBy;

        await _context.SaveChangesAsync(cancellationToken);

        return new ExamQuestionDto
        {
            Id = examQuestion.Id,
            ExamId = examQuestion.ExamId,
            QuestionId = examQuestion.QuestionId,
            QuestionText = examQuestion.Question.QuestionText,
            QuestionType = (QuestionTypeDto)examQuestion.Question.QuestionType,
            QuestionTypeName = GetQuestionTypeName(examQuestion.Question.QuestionType),
            QuestionMark = examQuestion.QuestionMark,
            DefaultMark = examQuestion.Question.DefaultMark,
            QuestionOrder = examQuestion.QuestionOrder,
            IsRequired = examQuestion.IsRequired,
            DifficultyLevel = (DifficultyLevelDto)examQuestion.Question.DifficultyLevel,
            DifficultyLevelName = GetDifficultyLevelName(examQuestion.Question.DifficultyLevel),
            LessonId = examQuestion.Question.LessonId,
            LessonName = examQuestion.Question.Lesson?.NameAr ?? string.Empty,
            LessonNameLocalized = _languageService.GetLocalizedName(examQuestion.Question.Lesson?.NameAr, examQuestion.Question.Lesson?.NameEn),
            Options = examQuestion.Question.QuestionOptions.Select(o => new QuestionOptionDto
            {
                Id = o.Id,
                OptionText = o.OptionText,
                Order = o.Order,
                IsCorrect = o.IsCorrect
            }).ToList()
        };
    }

    public async Task<bool> RemoveQuestionFromExamAsync(int examQuestionId, string deletedBy, CancellationToken cancellationToken = default)
    {
        var examQuestion = await _context.ExamQuestions
            .Include(eq => eq.Exam)
            .FirstOrDefaultAsync(eq => eq.Id == examQuestionId && !eq.IsDeleted, cancellationToken);

        if (examQuestion == null)
            return false;

        if (examQuestion.Exam.IsPublished)
            throw new InvalidOperationException("Cannot remove questions from a published exam");

        // Check if there are student answers
        var hasAnswers = await _context.StudentExamAnswers
            .AnyAsync(sea => sea.ExamQuestionId == examQuestionId && !sea.IsDeleted, cancellationToken);

        if (hasAnswers)
            throw new InvalidOperationException("Cannot remove question that has student answers");

        // Soft delete
        examQuestion.IsDeleted = true;
        examQuestion.DeletedAt = DateTime.UtcNow;
        examQuestion.DeletedBy = deletedBy;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ReorderQuestionsAsync(int examId, List<int> examQuestionIds, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .FirstOrDefaultAsync(e => e.Id == examId && !e.IsDeleted, cancellationToken);

        if (exam == null)
            throw new InvalidOperationException("Exam not found");

        if (exam.IsPublished)
            throw new InvalidOperationException("Cannot reorder questions of a published exam");

        var examQuestions = await _context.ExamQuestions
            .Where(eq => eq.ExamId == examId && examQuestionIds.Contains(eq.Id) && !eq.IsDeleted)
            .ToListAsync(cancellationToken);

        if (examQuestions.Count != examQuestionIds.Count)
            throw new ArgumentException("Some exam questions not found");

        for (int i = 0; i < examQuestionIds.Count; i++)
        {
            var examQuestion = examQuestions.First(eq => eq.Id == examQuestionIds[i]);
            examQuestion.QuestionOrder = i + 1;
            examQuestion.ModifiedAt = DateTime.UtcNow;
            examQuestion.ModifiedBy = modifiedBy;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<decimal> CalculateTotalMarkAsync(int examId, CancellationToken cancellationToken = default)
    {
        var totalMark = await _context.ExamQuestions
            .Where(eq => eq.ExamId == examId && !eq.IsDeleted)
            .SumAsync(eq => eq.QuestionMark, cancellationToken);

        return totalMark;
    }

    #region Private Helper Methods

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
