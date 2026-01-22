using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.FinancialDashboard;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/financial-dashboard")]
[Authorize]
public class FinancialDashboardController : ControllerBase
{
    private readonly IFinancialDashboardService _service;
    private readonly ILogger<FinancialDashboardController> _logger;

    public FinancialDashboardController(
        IFinancialDashboardService service,
        ILogger<FinancialDashboardController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get financial dashboard data for a specific academic year
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<FinancialDashboardDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetDashboardData(
        [FromQuery] int academicYearId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (academicYearId <= 0)
            {
                return BadRequest(ApiResponse<FinancialDashboardDto>.FailureResponse("Academic year ID is required"));
            }

            var result = await _service.GetDashboardDataAsync(academicYearId, cancellationToken);
            
            if (result == null)
            {
                return NotFound(ApiResponse<FinancialDashboardDto>.FailureResponse("Academic year not found"));
            }

            var response = ApiResponse<FinancialDashboardDto>.SuccessResponse(result, "Dashboard data loaded successfully");
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading financial dashboard data for academic year {AcademicYearId}", academicYearId);
            return StatusCode(500, ApiResponse<FinancialDashboardDto>.FailureResponse("Failed to load dashboard data"));
        }
    }
}
