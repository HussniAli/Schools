using SMS.Application.Common;
using SMS.Application.DTOs.Questions;

namespace SMS.Application.Interfaces;

public interface IQuestionService
{
    /// <summary>
    /// Get paginated list of questions with filtering and sorting
    /// </summary>
    Task<PagedResult<QuestionListItemDto>> GetAllAsync(QuestionQueryParams queryParams, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get question details by ID including options
    /// </summary>
    Task<QuestionDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Create a new question with options
    /// </summary>
    Task<QuestionDetailsDto> CreateAsync(QuestionUpsertDto dto, string createdBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Update an existing question and its options
    /// </summary>
    Task<QuestionDetailsDto> UpdateAsync(int id, QuestionUpsertDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Soft delete a question
    /// </summary>
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get lesson lookup list filtered by course/unit
    /// </summary>
    Task<List<LessonLookupDto>> GetLessonLookupAsync(int? courseId = null, int? unitId = null, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get questions by lesson ID
    /// </summary>
    Task<List<QuestionListItemDto>> GetByLessonIdAsync(int lessonId, CancellationToken cancellationToken = default);
}
