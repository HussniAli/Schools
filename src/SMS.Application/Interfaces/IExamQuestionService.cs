using SMS.Application.Common;
using SMS.Application.DTOs.Questions;

namespace SMS.Application.Interfaces;

public interface IExamQuestionService
{
    /// <summary>
    /// Get all questions for an exam
    /// </summary>
    Task<ExamQuestionsListDto> GetExamQuestionsAsync(int examId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get available questions to add to exam (filtered by exam's selected lessons, or by course if no lessons selected)
    /// </summary>
    Task<List<AvailableQuestionDto>> GetAvailableQuestionsAsync(int examId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Add questions to an exam
    /// </summary>
    Task<ExamQuestionsListDto> AddQuestionsToExamAsync(AddExamQuestionsDto dto, string createdBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Update exam question (mark, order, required flag)
    /// </summary>
    Task<ExamQuestionDto> UpdateExamQuestionAsync(int examQuestionId, UpdateExamQuestionDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Remove question from exam
    /// </summary>
    Task<bool> RemoveQuestionFromExamAsync(int examQuestionId, string deletedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Reorder questions in exam
    /// </summary>
    Task<bool> ReorderQuestionsAsync(int examId, List<int> examQuestionIds, string modifiedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Calculate total mark for exam
    /// </summary>
    Task<decimal> CalculateTotalMarkAsync(int examId, CancellationToken cancellationToken = default);
}
