using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Questions;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/exams/{examId}/questions")]
[Authorize(Roles = "Admin")]
public class ExamQuestionsController : ControllerBase
{
    private readonly IExamQuestionService _examQuestionService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<ExamQuestionsController> _logger;

    public ExamQuestionsController(
        IExamQuestionService examQuestionService,
        ICurrentUserService currentUserService,
        ILogger<ExamQuestionsController> logger)
    {
        _examQuestionService = examQuestionService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get all questions for an exam
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ExamQuestionsListDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetExamQuestions(int examId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _examQuestionService.GetExamQuestionsAsync(examId, cancellationToken);
            return Ok(new ApiResponse<ExamQuestionsListDto>
            {
                Success = true,
                Data = result,
                Message = "Exam questions retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exam questions for exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve exam questions",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get available questions to add to exam (filtered by exam's selected lessons, or by course if no lessons selected)
    /// </summary>
    [HttpGet("available")]
    [ProducesResponseType(typeof(ApiResponse<List<AvailableQuestionDto>>), 200)]
    public async Task<IActionResult> GetAvailableQuestions(int examId, CancellationToken cancellationToken)
    {
        try
        {
            var questions = await _examQuestionService.GetAvailableQuestionsAsync(examId, cancellationToken);
            return Ok(new ApiResponse<List<AvailableQuestionDto>>
            {
                Success = true,
                Data = questions,
                Message = "Available questions retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving available questions for exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve available questions",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Add questions to an exam
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ExamQuestionsListDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> AddQuestionsToExam(int examId, [FromBody] AddExamQuestionsDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (dto.ExamId != examId)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Exam ID mismatch"
                });
            }

            var userId = _currentUserService.UserId ?? "system";
            var result = await _examQuestionService.AddQuestionsToExamAsync(dto, userId, cancellationToken);

            return Ok(new ApiResponse<ExamQuestionsListDto>
            {
                Success = true,
                Data = result,
                Message = "Questions added to exam successfully"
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
            _logger.LogError(ex, "Error adding questions to exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to add questions to exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Update exam question (mark, order, required flag)
    /// </summary>
    [HttpPut("{examQuestionId}")]
    [ProducesResponseType(typeof(ApiResponse<ExamQuestionDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateExamQuestion(int examId, int examQuestionId, [FromBody] UpdateExamQuestionDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var result = await _examQuestionService.UpdateExamQuestionAsync(examQuestionId, dto, userId, cancellationToken);

            return Ok(new ApiResponse<ExamQuestionDto>
            {
                Success = true,
                Data = result,
                Message = "Exam question updated successfully"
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
            _logger.LogError(ex, "Error updating exam question {ExamQuestionId}", examQuestionId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to update exam question",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Remove question from exam
    /// </summary>
    [HttpDelete("{examQuestionId}")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RemoveQuestionFromExam(int examId, int examQuestionId, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var success = await _examQuestionService.RemoveQuestionFromExamAsync(examQuestionId, userId, cancellationToken);

            if (!success)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Exam question not found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Question removed from exam successfully"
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
            _logger.LogError(ex, "Error removing question from exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to remove question from exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Reorder questions in exam
    /// </summary>
    [HttpPost("reorder")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ReorderQuestions(int examId, [FromBody] List<int> examQuestionIds, CancellationToken cancellationToken)
    {
        try
        {
            var userId = _currentUserService.UserId ?? "system";
            var success = await _examQuestionService.ReorderQuestionsAsync(examId, examQuestionIds, userId, cancellationToken);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Questions reordered successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reordering questions for exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to reorder questions",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Calculate total mark for exam
    /// </summary>
    [HttpGet("total-mark")]
    [ProducesResponseType(typeof(ApiResponse<decimal>), 200)]
    public async Task<IActionResult> GetTotalMark(int examId, CancellationToken cancellationToken)
    {
        try
        {
            var totalMark = await _examQuestionService.CalculateTotalMarkAsync(examId, cancellationToken);
            return Ok(new ApiResponse<decimal>
            {
                Success = true,
                Data = totalMark,
                Message = "Total mark calculated successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating total mark for exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to calculate total mark",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
