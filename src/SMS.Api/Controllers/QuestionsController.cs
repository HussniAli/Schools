using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Questions;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/questions")]
[Authorize(Roles = "Admin,Teacher")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionService _questionService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<QuestionsController> _logger;

    public QuestionsController(
        IQuestionService questionService,
        ICurrentUserService currentUserService,
        ILogger<QuestionsController> logger)
    {
        _questionService = questionService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of questions with filtering and sorting
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<QuestionListItemDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetQuestions([FromQuery] QuestionQueryParams queryParams, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _questionService.GetAllAsync(queryParams, cancellationToken);
            return Ok(new ApiResponse<PagedResult<QuestionListItemDto>>
            {
                Success = true,
                Data = result,
                Message = "Questions retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving questions");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve questions",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get question details by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<QuestionDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetQuestionById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var question = await _questionService.GetByIdAsync(id, cancellationToken);
            
            if (question == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Question not found"
                });
            }

            return Ok(new ApiResponse<QuestionDetailsDto>
            {
                Success = true,
                Data = question,
                Message = "Question retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving question {QuestionId}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve question",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Create a new question
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<QuestionDetailsDto>), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateQuestion([FromBody] QuestionUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var question = await _questionService.CreateAsync(dto, userId, cancellationToken);

            return CreatedAtAction(
                nameof(GetQuestionById),
                new { id = question.Id },
                new ApiResponse<QuestionDetailsDto>
                {
                    Success = true,
                    Data = question,
                    Message = "Question created successfully"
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
            _logger.LogError(ex, "Error creating question");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to create question",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Update an existing question
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<QuestionDetailsDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateQuestion(int id, [FromBody] QuestionUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var question = await _questionService.UpdateAsync(id, dto, userId, cancellationToken);

            return Ok(new ApiResponse<QuestionDetailsDto>
            {
                Success = true,
                Data = question,
                Message = "Question updated successfully"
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
            _logger.LogError(ex, "Error updating question {QuestionId}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to update question",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Delete a question (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteQuestion(int id, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var success = await _questionService.DeleteAsync(id, userId, cancellationToken);

            if (!success)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Question not found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Question deleted successfully"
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
            _logger.LogError(ex, "Error deleting question {QuestionId}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to delete question",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get lesson lookup list for dropdowns
    /// </summary>
    [HttpGet("lessons/lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<LessonLookupDto>>), 200)]
    public async Task<IActionResult> GetLessonLookup([FromQuery] int? courseId, [FromQuery] int? unitId, CancellationToken cancellationToken)
    {
        try
        {
            var lessons = await _questionService.GetLessonLookupAsync(courseId, unitId, cancellationToken);
            
            return Ok(new ApiResponse<List<LessonLookupDto>>
            {
                Success = true,
                Data = lessons,
                Message = "Lessons retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving lesson lookup");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve lessons",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get questions by lesson ID
    /// </summary>
    [HttpGet("lessons/{lessonId}")]
    [ProducesResponseType(typeof(ApiResponse<List<QuestionListItemDto>>), 200)]
    public async Task<IActionResult> GetQuestionsByLesson(int lessonId, CancellationToken cancellationToken)
    {
        try
        {
            var questions = await _questionService.GetByLessonIdAsync(lessonId, cancellationToken);
            
            return Ok(new ApiResponse<List<QuestionListItemDto>>
            {
                Success = true,
                Data = questions,
                Message = "Questions retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving questions for lesson {LessonId}", lessonId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve questions",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
