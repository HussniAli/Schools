using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.AdminUsers;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/admin-users")]
[Authorize]
public class AdminUsersController : ControllerBase
{
    private readonly IAdminUserService _service;
    private readonly ILogger<AdminUsersController> _logger;

    public AdminUsersController(
        IAdminUserService service,
        ILogger<AdminUsersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get all admin users with pagination
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AdminUserListItemDto>>), 200)]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationParams paginationParams,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _service.GetAllAsync(paginationParams, cancellationToken);
            var response = ApiResponse<PagedResult<AdminUserListItemDto>>.SuccessResponse(result, "Admin users loaded successfully");
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading admin users");
            return StatusCode(500, ApiResponse<PagedResult<AdminUserListItemDto>>.FailureResponse("Failed to load admin users"));
        }
    }

    /// <summary>
    /// Get admin user by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<AdminUserDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<AdminUserDetailsDto>.FailureResponse("Admin user not found"));
            }
            var response = ApiResponse<AdminUserDetailsDto>.SuccessResponse(result, "Admin user loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading admin user {Id}", id);
            return StatusCode(500, ApiResponse<AdminUserDetailsDto>.FailureResponse("Failed to load admin user"));
        }
    }

    /// <summary>
    /// Create or update admin user (if Id is null/empty create, else update)
    /// </summary>
    [HttpPost("add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Upsert([FromBody] AdminUserUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid model"));
            }

            var userId = User.Identity?.Name ?? "System";
            var result = await _service.UpsertAsync(dto, userId, cancellationToken);
            var response = ApiResponse<object>.SuccessResponse(
                new { id = result },
                string.IsNullOrEmpty(dto.Id) ? "Admin user created successfully" : "Admin user updated successfully"
            );
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation while saving admin user");
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving admin user");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to save admin user"));
        }
    }

    /// <summary>
    /// Delete admin user
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        try
        {
            var deletedBy = User.Identity?.Name ?? "System";
            var deleted = await _service.DeleteAsync(id, deletedBy, cancellationToken);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Admin user not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Admin user deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting admin user {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete admin user"));
        }
    }
}
