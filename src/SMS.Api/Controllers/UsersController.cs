using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Users;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUsersService _service;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        IUsersService service,
        ILogger<UsersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get summary of active users by role/type
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ApiResponse<UsersSummaryDto>), 200)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _service.GetUsersSummaryAsync(cancellationToken);
            var response = ApiResponse<UsersSummaryDto>.SuccessResponse(result, "Users summary loaded successfully");
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading users summary");
            return StatusCode(500, ApiResponse<UsersSummaryDto>.FailureResponse("Failed to load users summary"));
        }
    }
}
