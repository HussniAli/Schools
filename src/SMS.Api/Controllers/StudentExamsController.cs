using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Questions;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/student-exams")]
[Authorize]
public class StudentExamsController : ControllerBase
{
    private readonly IStudentExamService _studentExamService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<StudentExamsController> _logger;

    public StudentExamsController(
        IStudentExamService studentExamService,
        ICurrentUserService currentUserService,
        ILogger<StudentExamsController> logger)
    {
        _studentExamService = studentExamService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get exam for taking (student view)
    /// </summary>
    [HttpGet("{examId}/take")]
    [ProducesResponseType(typeof(ApiResponse<ExamTakingDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetExamForTaking(int examId, CancellationToken cancellationToken)
    {
        try
        {
            var studentId = await GetStudentIdAsync(cancellationToken);
            if (studentId == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student ID not found"
                });
            }

            var exam = await _studentExamService.GetExamForTakingAsync(examId, studentId.Value, cancellationToken);
            
            if (exam == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Exam not found"
                });
            }

            return Ok(new ApiResponse<ExamTakingDto>
            {
                Success = true,
                Data = exam,
                Message = "Exam retrieved successfully"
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
            _logger.LogError(ex, "Error retrieving exam for taking {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Start an exam attempt
    /// </summary>
    [HttpPost("{examId}/start")]
    [ProducesResponseType(typeof(ApiResponse<StudentExamAttemptDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> StartExam(int examId, CancellationToken cancellationToken)
    {
        try
        {
            var studentId = await GetStudentIdAsync(cancellationToken);
            if (studentId == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student ID not found"
                });
            }

            var attempt = await _studentExamService.StartExamAsync(examId, studentId.Value, cancellationToken);

            return Ok(new ApiResponse<StudentExamAttemptDto>
            {
                Success = true,
                Data = attempt,
                Message = "Exam started successfully"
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
            _logger.LogError(ex, "Error starting exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to start exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Save exam answers (auto-save during exam)
    /// </summary>
    [HttpPost("attempts/{attemptId}/save-answers")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> SaveAnswers(int attemptId, [FromBody] List<StudentAnswerItemDto> answers, CancellationToken cancellationToken)
    {
        try
        {
            var success = await _studentExamService.SaveAnswersAsync(attemptId, answers, cancellationToken);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Answers saved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving answers for attempt {AttemptId}", attemptId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to save answers",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Submit exam (final submission)
    /// </summary>
    [HttpPost("attempts/{attemptId}/submit")]
    [ProducesResponseType(typeof(ApiResponse<StudentExamAttemptDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> SubmitExam(int attemptId, [FromBody] List<StudentAnswerItemDto> answers, CancellationToken cancellationToken)
    {
        try
        {
            var attempt = await _studentExamService.SubmitExamAsync(attemptId, answers, cancellationToken);

            return Ok(new ApiResponse<StudentExamAttemptDto>
            {
                Success = true,
                Data = attempt,
                Message = "Exam submitted successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting exam attempt {AttemptId}", attemptId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to submit exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get student exam attempt details
    /// </summary>
    [HttpGet("attempts/{attemptId}")]
    [ProducesResponseType(typeof(ApiResponse<StudentExamAttemptDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetAttempt(int attemptId, CancellationToken cancellationToken)
    {
        try
        {
            var attempt = await _studentExamService.GetAttemptByIdAsync(attemptId, cancellationToken);
            
            if (attempt == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Exam attempt not found"
                });
            }

            return Ok(new ApiResponse<StudentExamAttemptDto>
            {
                Success = true,
                Data = attempt,
                Message = "Exam attempt retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exam attempt {AttemptId}", attemptId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve exam attempt",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get student's exam results
    /// </summary>
    [HttpGet("results")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<StudentExamResultListItemDto>>), 200)]
    public async Task<IActionResult> GetStudentResults([FromQuery] int? examId, CancellationToken cancellationToken)
    {
        try
        {
            var studentId = await GetStudentIdAsync(cancellationToken);
            if (studentId == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Student ID not found"
                });
            }

            var results = await _studentExamService.GetStudentResultsAsync(studentId.Value, examId, cancellationToken);

            return Ok(new ApiResponse<PagedResult<StudentExamResultListItemDto>>
            {
                Success = true,
                Data = results,
                Message = "Exam results retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving student exam results");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve exam results",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Grade essay answer (teacher/admin action)
    /// </summary>
    [HttpPost("answers/grade-essay")]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType(typeof(ApiResponse<StudentExamAnswerDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GradeEssayAnswer([FromBody] GradeEssayAnswerDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var gradedBy = _currentUserService.UserId ?? "system";
            var answer = await _studentExamService.GradeEssayAnswerAsync(dto, gradedBy, cancellationToken);

            return Ok(new ApiResponse<StudentExamAnswerDto>
            {
                Success = true,
                Data = answer,
                Message = "Essay answer graded successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error grading essay answer");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to grade essay answer",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Get exam attempts for an exam (teacher/admin view)
    /// </summary>
    [HttpGet("exams/{examId}/attempts")]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType(typeof(ApiResponse<List<StudentExamAttemptDto>>), 200)]
    public async Task<IActionResult> GetExamAttempts(int examId, CancellationToken cancellationToken)
    {
        try
        {
            var attempts = await _studentExamService.GetExamAttemptsAsync(examId, cancellationToken);

            return Ok(new ApiResponse<List<StudentExamAttemptDto>>
            {
                Success = true,
                Data = attempts,
                Message = "Exam attempts retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving exam attempts for exam {ExamId}", examId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to retrieve exam attempts",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Auto-grade exam (for MCQ/TrueFalse questions)
    /// </summary>
    [HttpPost("attempts/{attemptId}/auto-grade")]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType(typeof(ApiResponse<StudentExamAttemptDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> AutoGradeExam(int attemptId, CancellationToken cancellationToken)
    {
        try
        {
            var attempt = await _studentExamService.AutoGradeExamAsync(attemptId, cancellationToken);

            return Ok(new ApiResponse<StudentExamAttemptDto>
            {
                Success = true,
                Data = attempt,
                Message = "Exam auto-graded successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error auto-grading exam attempt {AttemptId}", attemptId);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Failed to auto-grade exam",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    #region Private Helper Methods

    private async Task<int?> GetStudentIdAsync(CancellationToken cancellationToken = default)
    {
        return await _currentUserService.GetCurrentStudentIdAsync(cancellationToken);
    }

    #endregion
}
