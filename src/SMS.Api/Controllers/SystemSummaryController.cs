using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.SystemSummary;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

/// <summary>
/// Controller for system-wide summary statistics
/// </summary>
[ApiController]
[Route("api/admin/system-summary")]
[Authorize(Roles = "Admin")]
public class SystemSummaryController : ControllerBase
{
    private readonly ISystemSummaryService _service;
    private readonly ILogger<SystemSummaryController> _logger;

    public SystemSummaryController(
        ISystemSummaryService service,
        ILogger<SystemSummaryController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get summary statistics for all system modules (admin dashboard)
    /// </summary>
    /// <remarks>
    /// Returns counts for:
    /// - Educational Stages
    /// - School Data
    /// - Academic Years
    /// - Grades and Sections
    /// - Subjects
    /// - Financial Years
    /// - Permissions
    /// - Courses
    /// - Schedules
    /// - Fees
    /// - Evaluation Criteria
    /// - Student Promotions
    /// </remarks>
    /// <response code="200">Returns the system summary with all module counts</response>
    /// <response code="401">If user is not authenticated</response>
    /// <response code="403">If user is not an admin</response>
    /// <response code="500">If an error occurs while retrieving the summary</response>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ApiResponse<SystemSummaryDto>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(typeof(ApiResponse<SystemSummaryDto>), 500)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Fetching system summary for admin dashboard");
            
            var result = await _service.GetSystemSummaryAsync(cancellationToken);
            var response = ApiResponse<SystemSummaryDto>.SuccessResponse(
                result, 
                "System summary loaded successfully"
            );
            
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            
            _logger.LogInformation("System summary retrieved successfully");
            
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading system summary");
            return StatusCode(500, ApiResponse<SystemSummaryDto>.FailureResponse(
                "Failed to load system summary. Please try again later."
            ));
        }
    }
}
