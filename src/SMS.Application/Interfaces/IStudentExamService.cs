using SMS.Application.Common;
using SMS.Application.DTOs.Questions;

namespace SMS.Application.Interfaces;

public interface IStudentExamService
{
    /// <summary>
    /// Get exam for taking (student view)
    /// </summary>
    Task<ExamTakingDto?> GetExamForTakingAsync(int examId, int studentId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Start an exam attempt
    /// </summary>
    Task<StudentExamAttemptDto> StartExamAsync(int examId, int studentId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Save exam answers (auto-save during exam)
    /// </summary>
    Task<bool> SaveAnswersAsync(int studentExamAttemptId, List<StudentAnswerItemDto> answers, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Submit exam (final submission)
    /// </summary>
    Task<StudentExamAttemptDto> SubmitExamAsync(int studentExamAttemptId, List<StudentAnswerItemDto> answers, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get student exam attempt details
    /// </summary>
    Task<StudentExamAttemptDto?> GetAttemptByIdAsync(int attemptId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get student's exam results
    /// </summary>
    Task<PagedResult<StudentExamResultListItemDto>> GetStudentResultsAsync(int studentId, int? examId = null, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Grade essay answer (teacher action)
    /// </summary>
    Task<StudentExamAnswerDto> GradeEssayAnswerAsync(GradeEssayAnswerDto dto, string gradedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get exam attempts for an exam (teacher/admin view)
    /// </summary>
    Task<List<StudentExamAttemptDto>> GetExamAttemptsAsync(int examId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Auto-grade exam (for MCQ/TrueFalse questions)
    /// </summary>
    Task<StudentExamAttemptDto> AutoGradeExamAsync(int studentExamAttemptId, CancellationToken cancellationToken = default);
}
