using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Exams;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/exams")]
[Authorize(Roles = "Admin")]
public class ExamsController : ControllerBase
{
    private readonly IExamService _examService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<ExamsController> _logger;

    public ExamsController(
        IExamService examService,
        ICurrentUserService currentUserService,
        ILogger<ExamsController> logger)
    {
        _examService = examService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of exams with filtering and sorting
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/exams?pageNumber=1&amp;pageSize=10&amp;searchTerm=Math&amp;courseId=1&amp;isPublished=true
    /// 
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ExamListItemDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetExams([FromQuery] ExamQueryParams queryParams, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _examService.GetAllAsync(queryParams, cancellationToken);
            return Ok(new ApiResponse<PagedResult<ExamListItemDto>>
            {
                Success = true,
                Data = result,
                Message = "Exams retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exams");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve exams",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get exam details by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ExamDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetExamById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var exam = await _examService.GetByIdAsync(id, cancellationToken);
            
            if (exam == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Exam not found"
                });
            }

            return Ok(new ApiResponse<ExamDetailsDto>
            {
                Success = true,
                Data = exam,
                Message = "Exam retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exam {ExamId}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Create a new exam with sections
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/exams
    ///     {
    ///        "courseId": 1,
    ///        "title": "Midterm Exam - Mathematics",
    ///        "description": "Covers chapters 1-5",
    ///        "durationMinutes": 90,
    ///        "startDate": "2026-02-01T09:00:00Z",
    ///        "endDate": "2026-02-01T10:30:00Z",
    ///        "sectionIds": [1, 2, 3]
    ///     }
    /// 
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ExamDetailsDto>), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateExam([FromBody] ExamUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var exam = await _examService.CreateAsync(dto, userId, cancellationToken);

            return CreatedAtAction(
                nameof(GetExamById),
                new { id = exam.Id },
                new ApiResponse<ExamDetailsDto>
                {
                    Success = true,
                    Data = exam,
                    Message = "Exam created successfully"
                });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Validation failed",
                Errors = new List<string> { ex.Message }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating exam");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to create exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Update an existing exam
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     PUT /api/exams/1
    ///     {
    ///        "courseId": 1,
    ///        "title": "Updated Exam Title",
    ///        "description": "Updated description",
    ///        "durationMinutes": 120,
    ///        "startDate": "2026-02-01T09:00:00Z",
    ///        "endDate": "2026-02-01T11:00:00Z",
    ///        "sectionIds": [1, 2, 3, 4]
    ///     }
    /// 
    /// </remarks>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ExamDetailsDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateExam(int id, [FromBody] ExamUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var exam = await _examService.UpdateAsync(id, dto, userId, cancellationToken);

            return Ok(new ApiResponse<ExamDetailsDto>
            {
                Success = true,
                Data = exam,
                Message = "Exam updated successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Validation failed",
                Errors = new List<string> { ex.Message }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating exam {ExamId}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to update exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Publish an exam (set IsPublished = true)
    /// </summary>
    [HttpPost("{id}/publish")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> PublishExam(int id, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var success = await _examService.PublishAsync(id, userId, cancellationToken);

            if (!success)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Exam not found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Exam published successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing exam {ExamId}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to publish exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Delete an exam (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteExam(int id, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var success = await _examService.DeleteAsync(id, userId, cancellationToken);

            if (!success)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Exam not found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Exam deleted successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting exam {ExamId}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to delete exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get section lookup list for dropdowns (optionally filtered by gradeId)
    /// </summary>
    [HttpGet("sections/lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<SectionLookupDto>>), 200)]
    public async Task<IActionResult> GetSectionLookup([FromQuery] int? gradeId, CancellationToken cancellationToken)
    {
        try
        {
            var sections = await _examService.GetSectionLookupAsync(gradeId, cancellationToken);
            
            return Ok(new ApiResponse<List<SectionLookupDto>>
            {
                Success = true,
                Data = sections,
                Message = "Sections retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving section lookup");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve sections",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    #region Exam Results (existing endpoints)

    /// <summary>
    /// Get exam results for a specific exam
    /// </summary>
    [HttpGet("{examId}/results")]
    [ProducesResponseType(typeof(ApiResponse<List<ExamResultDto>>), 200)]
    public async Task<IActionResult> GetExamResults(int examId, CancellationToken cancellationToken)
    {
        try
        {
            var results = await _examService.GetExamResultsAsync(examId, cancellationToken);
            return Ok(new ApiResponse<List<ExamResultDto>>
            {
                Success = true,
                Data = results,
                Message = "Exam results retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exam results for exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve exam results",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Record exam result for a student
    /// </summary>
    [HttpPost("results")]
    [ProducesResponseType(typeof(ApiResponse<ExamResultDto>), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> RecordExamResult([FromBody] CreateExamResultDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var result = await _examService.RecordResultAsync(dto, userId, cancellationToken);

            return CreatedAtAction(
                nameof(GetExamResults),
                new { examId = dto.ExamId },
                new ApiResponse<ExamResultDto>
                {
                    Success = true,
                    Data = result,
                    Message = "Exam result recorded successfully"
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording exam result");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to record exam result",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    #endregion
}
