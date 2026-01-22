using SMS.Application.Common;
using SMS.Application.DTOs.Exams;

namespace SMS.Application.Interfaces;

public interface IExamService
{
    /// <summary>
    /// Get paginated list of exams with filtering and sorting
    /// </summary>
    Task<PagedResult<ExamListItemDto>> GetAllAsync(ExamQueryParams queryParams, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get exam details by ID including sections
    /// </summary>
    Task<ExamDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Create a new exam with sections
    /// </summary>
    Task<ExamDetailsDto> CreateAsync(ExamUpsertDto dto, string createdBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Update an existing exam and replace its sections
    /// </summary>
    Task<ExamDetailsDto> UpdateAsync(int id, ExamUpsertDto dto, string modifiedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Publish an exam (set IsPublished = true)
    /// </summary>
    Task<bool> PublishAsync(int id, string modifiedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Soft delete an exam
    /// </summary>
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get section lookup list filtered by grade
    /// </summary>
    Task<List<SectionLookupDto>> GetSectionLookupAsync(int? gradeId = null, CancellationToken cancellationToken = default);
    
    // Results
    Task<List<ExamResultDto>> GetExamResultsAsync(int examId, CancellationToken cancellationToken = default);
    Task<List<ExamResultDto>> GetStudentResultsAsync(int studentId, CancellationToken cancellationToken = default);
    Task<ExamResultDto> RecordResultAsync(CreateExamResultDto dto, string createdBy, CancellationToken cancellationToken = default);
}
