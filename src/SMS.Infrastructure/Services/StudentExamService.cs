using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Questions;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class StudentExamService : IStudentExamService
{
    private readonly ApplicationDbContext _context;
    private readonly ILanguageService _languageService;

    public StudentExamService(ApplicationDbContext context, ILanguageService languageService)
    {
        _context = context;
        _languageService = languageService;
    }

    public async Task<ExamTakingDto?> GetExamForTakingAsync(int examId, int studentId, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .Include(e => e.Course)
            .Include(e => e.ExamQuestions.Where(eq => !eq.IsDeleted))
                .ThenInclude(eq => eq.Question)
                    .ThenInclude(q => q.QuestionOptions.OrderBy(o => o.Order))
            .Include(e => e.ExamQuestions.Where(eq => !eq.IsDeleted))
                .ThenInclude(eq => eq.Question)
                    .ThenInclude(q => q.Lesson)
            .FirstOrDefaultAsync(e => e.Id == examId && !e.IsDeleted, cancellationToken);

        if (exam == null)
            return null;

        if (!exam.IsPublished)
            throw new InvalidOperationException("Exam is not published yet");

        // Check if exam is available
        var now = DateTime.UtcNow;
        if (now < exam.StartDate)
            throw new InvalidOperationException("Exam has not started yet");
        if (now > exam.EndDate)
            throw new InvalidOperationException("Exam has ended");

        // Get current attempt (if exists)
        var currentAttempt = await _context.StudentExamAttempts
            .Include(sea => sea.StudentExamAnswers)
            .FirstOrDefaultAsync(sea => sea.ExamId == examId && 
                                       sea.StudentId == studentId && 
                                       sea.Status != ExamStatus.Graded &&
                                       !sea.IsDeleted, cancellationToken);

        var totalMark = exam.ExamQuestions.Sum(eq => eq.QuestionMark);

        var questions = exam.ExamQuestions
            .OrderBy(eq => eq.QuestionOrder)
            .Select(eq => new ExamQuestionForTakingDto
            {
                ExamQuestionId = eq.Id,
                QuestionId = eq.QuestionId,
                QuestionText = eq.Question.QuestionText,
                QuestionType = (QuestionTypeDto)eq.Question.QuestionType,
                QuestionTypeName = GetQuestionTypeName(eq.Question.QuestionType),
                QuestionMark = eq.QuestionMark,
                QuestionOrder = eq.QuestionOrder,
                IsRequired = eq.IsRequired,
                Options = eq.Question.QuestionOptions.Select(o => new QuestionOptionDto
                {
                    Id = o.Id,
                    OptionText = o.OptionText,
                    Order = o.Order,
                    IsCorrect = false // Don't show correct answer to student
                }).ToList(),
                SelectedOptionId = currentAttempt?.StudentExamAnswers.FirstOrDefault(sea => sea.ExamQuestionId == eq.Id)?.SelectedOptionId,
                AnswerText = currentAttempt?.StudentExamAnswers.FirstOrDefault(sea => sea.ExamQuestionId == eq.Id)?.AnswerText,
                HasAnswer = currentAttempt != null && currentAttempt.StudentExamAnswers.Any(sea => sea.ExamQuestionId == eq.Id)
            }).ToList();

        StudentExamAttemptDto? attemptDto = null;
        if (currentAttempt != null)
        {
            attemptDto = MapToAttemptDto(currentAttempt);
        }

        return new ExamTakingDto
        {
            ExamId = exam.Id,
            ExamTitle = exam.Title,
            Description = exam.Description,
            DurationMinutes = exam.DurationMinutes,
            StartDate = exam.StartDate,
            EndDate = exam.EndDate,
            TotalMark = totalMark,
            QuestionsCount = questions.Count,
            ExamType = exam.ExamType,
            Questions = questions,
            CurrentAttempt = attemptDto
        };
    }

    public async Task<StudentExamAttemptDto> StartExamAsync(int examId, int studentId, CancellationToken cancellationToken = default)
    {
        var exam = await _context.Exams
            .Include(e => e.ExamQuestions.Where(eq => !eq.IsDeleted))
            .FirstOrDefaultAsync(e => e.Id == examId && !e.IsDeleted, cancellationToken);

        if (exam == null)
            throw new InvalidOperationException("Exam not found");

        if (!exam.IsPublished)
            throw new InvalidOperationException("Exam is not published yet");

        // Check if exam is available
        var now = DateTime.UtcNow;
        if (now < exam.StartDate)
            throw new InvalidOperationException("Exam has not started yet");
        if (now > exam.EndDate)
            throw new InvalidOperationException("Exam has ended");

        // Check if student already has an active attempt
        var existingAttempt = await _context.StudentExamAttempts
            .FirstOrDefaultAsync(sea => sea.ExamId == examId && 
                                       sea.StudentId == studentId && 
                                       sea.Status != ExamStatus.Graded &&
                                       !sea.IsDeleted, cancellationToken);

        if (existingAttempt != null)
            return MapToAttemptDto(existingAttempt);

        // Calculate total mark
        var totalMark = exam.ExamQuestions.Sum(eq => eq.QuestionMark);

        // Create new attempt
        var attempt = new StudentExamAttempt
        {
            ExamId = examId,
            StudentId = studentId,
            StartTime = now,
            Status = ExamStatus.Started,
            TotalMark = totalMark,
            ObtainedMark = 0,
            CreatedAt = now,
            CreatedBy = studentId.ToString()
        };

        _context.StudentExamAttempts.Add(attempt);
        await _context.SaveChangesAsync(cancellationToken);

        // Initialize answer records for all questions
        var answers = exam.ExamQuestions.Select(eq => new StudentExamAnswer
        {
            StudentExamAttemptId = attempt.Id,
            ExamQuestionId = eq.Id,
            QuestionId = eq.QuestionId,
            QuestionMark = eq.QuestionMark,
            ObtainedMark = 0,
            IsGraded = false,
            CreatedAt = now,
            CreatedBy = studentId.ToString()
        }).ToList();

        _context.StudentExamAnswers.AddRange(answers);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToAttemptDto(attempt);
    }

    public async Task<bool> SaveAnswersAsync(int studentExamAttemptId, List<StudentAnswerItemDto> answers, CancellationToken cancellationToken = default)
    {
        var attempt = await _context.StudentExamAttempts
            .Include(sea => sea.Exam)
            .FirstOrDefaultAsync(sea => sea.Id == studentExamAttemptId && !sea.IsDeleted, cancellationToken);

        if (attempt == null)
            throw new InvalidOperationException("Exam attempt not found");

        if (attempt.Status == ExamStatus.Submitted || attempt.Status == ExamStatus.Graded)
            throw new InvalidOperationException("Cannot save answers to a submitted or graded exam");

        // Check if exam time has expired
        var now = DateTime.UtcNow;
        if (now > attempt.Exam.EndDate)
            throw new InvalidOperationException("Exam time has expired");

        var examQuestionIds = answers.Select(a => a.ExamQuestionId).ToList();
        var studentAnswers = await _context.StudentExamAnswers
            .Where(sea => sea.StudentExamAttemptId == studentExamAttemptId && 
                         examQuestionIds.Contains(sea.ExamQuestionId) &&
                         !sea.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var answerDto in answers)
        {
            var studentAnswer = studentAnswers.FirstOrDefault(sea => sea.ExamQuestionId == answerDto.ExamQuestionId);
            if (studentAnswer == null)
                continue;

            studentAnswer.SelectedOptionId = answerDto.SelectedOptionId;
            studentAnswer.AnswerText = answerDto.AnswerText;
            studentAnswer.ModifiedAt = now;
            studentAnswer.ModifiedBy = attempt.StudentId.ToString();
        }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<StudentExamAttemptDto> SubmitExamAsync(int studentExamAttemptId, List<StudentAnswerItemDto> answers, CancellationToken cancellationToken = default)
    {
        var attempt = await _context.StudentExamAttempts
            .Include(sea => sea.Exam)
            .FirstOrDefaultAsync(sea => sea.Id == studentExamAttemptId && !sea.IsDeleted, cancellationToken);

        if (attempt == null)
            throw new InvalidOperationException("Exam attempt not found");

        if (attempt.Status == ExamStatus.Submitted || attempt.Status == ExamStatus.Graded)
            throw new InvalidOperationException("Exam has already been submitted");

        var now = DateTime.UtcNow;

        // Save all answers first
        await SaveAnswersAsync(studentExamAttemptId, answers, cancellationToken);

        // Auto-grade MCQ and TrueFalse questions
        await AutoGradeExamAsync(studentExamAttemptId, cancellationToken);

        // Update attempt status
        attempt.Status = ExamStatus.Submitted;
        attempt.SubmittedAt = now;
        attempt.EndTime = now;
        attempt.ModifiedAt = now;
        attempt.ModifiedBy = attempt.StudentId.ToString();

        await _context.SaveChangesAsync(cancellationToken);

        return MapToAttemptDto(attempt);
    }

    public async Task<StudentExamAttemptDto?> GetAttemptByIdAsync(int attemptId, CancellationToken cancellationToken = default)
    {
        var attempt = await _context.StudentExamAttempts
            .Include(sea => sea.Exam)
            .Include(sea => sea.Student)
                .ThenInclude(s => s.User)
            .Include(sea => sea.StudentExamAnswers)
                .ThenInclude(sea => sea.ExamQuestion)
                    .ThenInclude(eq => eq.Question)
                        .ThenInclude(q => q.QuestionOptions.OrderBy(o => o.Order))
            .FirstOrDefaultAsync(sea => sea.Id == attemptId && !sea.IsDeleted, cancellationToken);

        if (attempt == null)
            return null;

        return MapToAttemptDto(attempt);
    }

    public async Task<PagedResult<StudentExamResultListItemDto>> GetStudentResultsAsync(int studentId, int? examId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.StudentExamAttempts
            .Include(sea => sea.Exam)
                .ThenInclude(e => e.Course)
            .Where(sea => sea.StudentId == studentId && !sea.IsDeleted)
            .AsQueryable();

        if (examId.HasValue)
        {
            query = query.Where(sea => sea.ExamId == examId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var attempts = await query
            .OrderByDescending(sea => sea.StartTime)
            .ToListAsync(cancellationToken);

        var items = attempts.Select(sea => new StudentExamResultListItemDto
        {
            Id = sea.Id,
            ExamId = sea.ExamId,
            ExamTitle = sea.Exam.Title,
            CourseId = sea.Exam.CourseId,
            CourseName = sea.Exam.Course?.BookNameAr ?? string.Empty,
            CourseNameLocalized = _languageService.GetLocalizedName(sea.Exam.Course?.BookNameAr, sea.Exam.Course?.BookNameEn),
            StartTime = sea.StartTime,
            SubmittedAt = sea.SubmittedAt,
            GradedAt = sea.GradedAt,
            Status = (ExamStatusDto)sea.Status,
            StatusName = GetExamStatusName(sea.Status),
            TotalMark = sea.TotalMark,
            ObtainedMark = sea.ObtainedMark,
            Percentage = sea.TotalMark > 0 ? (sea.ObtainedMark / sea.TotalMark) * 100 : 0
        }).ToList();

        return new PagedResult<StudentExamResultListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = 1,
            PageSize = totalCount
        };
    }

    public async Task<StudentExamAnswerDto> GradeEssayAnswerAsync(GradeEssayAnswerDto dto, string gradedBy, CancellationToken cancellationToken = default)
    {
        var answer = await _context.StudentExamAnswers
            .Include(sea => sea.Question)
            .Include(sea => sea.ExamQuestion)
            .Include(sea => sea.StudentExamAttempt)
            .FirstOrDefaultAsync(sea => sea.Id == dto.StudentExamAnswerId && !sea.IsDeleted, cancellationToken);

        if (answer == null)
            throw new InvalidOperationException("Answer not found");

        if (answer.Question.QuestionType != QuestionType.Essay)
            throw new InvalidOperationException("Only essay questions can be manually graded");

        if (dto.ObtainedMark < 0 || dto.ObtainedMark > answer.QuestionMark)
            throw new ArgumentException($"Obtained mark must be between 0 and {answer.QuestionMark}");

        answer.ObtainedMark = dto.ObtainedMark;
        answer.IsGraded = true;
        answer.GradingNotes = dto.GradingNotes;
        answer.ModifiedAt = DateTime.UtcNow;
        answer.ModifiedBy = gradedBy;

        // Update attempt obtained mark
        var attempt = answer.StudentExamAttempt;
        var totalObtainedMark = await _context.StudentExamAnswers
            .Where(sea => sea.StudentExamAttemptId == attempt.Id && !sea.IsDeleted)
            .SumAsync(sea => sea.ObtainedMark, cancellationToken);

        attempt.ObtainedMark = totalObtainedMark;
        attempt.ModifiedAt = DateTime.UtcNow;
        attempt.ModifiedBy = gradedBy;

        // Check if all answers are graded
        var allGraded = await _context.StudentExamAnswers
            .Where(sea => sea.StudentExamAttemptId == attempt.Id && !sea.IsDeleted)
            .AllAsync(sea => sea.IsGraded, cancellationToken);

        if (allGraded && attempt.Status == ExamStatus.Submitted)
        {
            attempt.Status = ExamStatus.Graded;
            attempt.GradedAt = DateTime.UtcNow;
            attempt.GradedBy = gradedBy;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return MapToAnswerDto(answer, attempt.Status);
    }

    public async Task<List<StudentExamAttemptDto>> GetExamAttemptsAsync(int examId, CancellationToken cancellationToken = default)
    {
        var attempts = await _context.StudentExamAttempts
            .Include(sea => sea.Student)
                .ThenInclude(s => s.User)
            .Include(sea => sea.StudentExamAnswers)
            .Where(sea => sea.ExamId == examId && !sea.IsDeleted)
            .OrderByDescending(sea => sea.StartTime)
            .ToListAsync(cancellationToken);

        return attempts.Select(MapToAttemptDto).ToList();
    }

    public async Task<StudentExamAttemptDto> AutoGradeExamAsync(int studentExamAttemptId, CancellationToken cancellationToken = default)
    {
        var attempt = await _context.StudentExamAttempts
            .Include(sea => sea.StudentExamAnswers)
                .ThenInclude(sea => sea.Question)
                    .ThenInclude(q => q.QuestionOptions)
            .Include(sea => sea.StudentExamAnswers)
                .ThenInclude(sea => sea.SelectedOption)
            .FirstOrDefaultAsync(sea => sea.Id == studentExamAttemptId && !sea.IsDeleted, cancellationToken);

        if (attempt == null)
            throw new InvalidOperationException("Exam attempt not found");

        decimal totalObtainedMark = 0;

        foreach (var answer in attempt.StudentExamAnswers.Where(sea => !sea.IsDeleted))
        {
            // Auto-grade MCQ and TrueFalse questions
            if (answer.Question.QuestionType == QuestionType.MCQ || answer.Question.QuestionType == QuestionType.TrueFalse)
            {
                if (answer.SelectedOptionId.HasValue)
                {
                    var selectedOption = answer.Question.QuestionOptions.FirstOrDefault(o => o.Id == answer.SelectedOptionId.Value);
                    answer.IsCorrect = selectedOption?.IsCorrect ?? false;
                    answer.ObtainedMark = answer.IsCorrect.Value ? answer.QuestionMark : 0;
                    answer.IsGraded = true;
                }
                else
                {
                    answer.IsCorrect = false;
                    answer.ObtainedMark = 0;
                    answer.IsGraded = true;
                }
            }
            // Essay questions remain ungraded until teacher grades them

            totalObtainedMark += answer.ObtainedMark;
        }

        attempt.ObtainedMark = totalObtainedMark;
        attempt.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return MapToAttemptDto(attempt);
    }

    #region Private Helper Methods

    private StudentExamAttemptDto MapToAttemptDto(StudentExamAttempt attempt)
    {
        var answers = attempt.StudentExamAnswers
            .OrderBy(sea => sea.ExamQuestion.QuestionOrder)
            .Select(answer => MapToAnswerDto(answer, attempt.Status))
            .ToList();

        return new StudentExamAttemptDto
        {
            Id = attempt.Id,
            ExamId = attempt.ExamId,
            ExamTitle = attempt.Exam?.Title ?? string.Empty,
            StudentId = attempt.StudentId,
            StudentName = attempt.Student?.User?.FullName ?? string.Empty,
            StartTime = attempt.StartTime,
            EndTime = attempt.EndTime,
            SubmittedAt = attempt.SubmittedAt,
            GradedAt = attempt.GradedAt,
            Status = (ExamStatusDto)attempt.Status,
            StatusName = GetExamStatusName(attempt.Status),
            TotalMark = attempt.TotalMark,
            ObtainedMark = attempt.ObtainedMark,
            Percentage = attempt.TotalMark > 0 ? (attempt.ObtainedMark / attempt.TotalMark) * 100 : 0,
            GradedBy = attempt.GradedBy,
            Notes = attempt.Notes,
            Answers = answers
        };
    }

    private StudentExamAnswerDto MapToAnswerDto(StudentExamAnswer answer, ExamStatus attemptStatus)
    {
        return new StudentExamAnswerDto
        {
            Id = answer.Id,
            StudentExamAttemptId = answer.StudentExamAttemptId,
            ExamQuestionId = answer.ExamQuestionId,
            QuestionId = answer.QuestionId,
            QuestionText = answer.Question.QuestionText,
            QuestionType = (QuestionTypeDto)answer.Question.QuestionType,
            QuestionTypeName = GetQuestionTypeName(answer.Question.QuestionType),
            QuestionOrder = answer.ExamQuestion.QuestionOrder,
            QuestionMark = answer.QuestionMark,
            IsRequired = answer.ExamQuestion.IsRequired,
            SelectedOptionId = answer.SelectedOptionId,
            SelectedOptionText = answer.SelectedOption?.OptionText,
            AnswerText = answer.AnswerText,
            IsCorrect = answer.IsCorrect,
            ObtainedMark = answer.ObtainedMark,
            IsGraded = answer.IsGraded,
            GradingNotes = answer.GradingNotes,
            Options = answer.Question.QuestionOptions.Select(o => new QuestionOptionDto
            {
                Id = o.Id,
                OptionText = o.OptionText,
                Order = o.Order,
                IsCorrect = answer.IsGraded && attemptStatus == ExamStatus.Graded ? o.IsCorrect : false // Only show correct answer if graded
            }).ToList()
        };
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

    private static string GetExamStatusName(ExamStatus status)
    {
        return status switch
        {
            ExamStatus.Started => "Started",
            ExamStatus.Submitted => "Submitted",
            ExamStatus.Graded => "Graded",
            _ => "Unknown"
        };
    }

    #endregion
}
