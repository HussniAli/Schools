using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Auth;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

/// <summary>
/// Controller for managing current authenticated user information
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CurrentUserController : ControllerBase
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<CurrentUserController> _logger;

    public CurrentUserController(
        ICurrentUserService currentUserService,
        ILogger<CurrentUserController> logger)
    {
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get current authenticated user information
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<UserInfoDto>), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken = default)
    {
        try
        {
            var userInfo = await _currentUserService.GetCurrentUserInfoAsync(cancellationToken);
            var response = ApiResponse<UserInfoDto>.SuccessResponse(userInfo, "Current user information retrieved successfully");
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt");
            return Unauthorized(ApiResponse<UserInfoDto>.FailureResponse("User is not authenticated"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving current user information");
            return StatusCode(500, ApiResponse<UserInfoDto>.FailureResponse("Failed to retrieve user information"));
        }
    }

    /// <summary>
    /// Get current user's basic info from claims (without database call)
    /// </summary>
    [HttpGet("basic")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(401)]
    public IActionResult GetBasicInfo()
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Unauthorized(ApiResponse<object>.FailureResponse("User is not authenticated"));
            }

            var basicInfo = new
            {
                UserId = _currentUserService.UserId,
                Email = _currentUserService.Email,
                FullName = _currentUserService.FullName,
                Roles = _currentUserService.Roles,
                IsAuthenticated = _currentUserService.IsAuthenticated
            };

            var response = ApiResponse<object>.SuccessResponse(basicInfo, "Basic user information retrieved successfully");
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving basic user information");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to retrieve basic user information"));
        }
    }

    /// <summary>
    /// Check if current user has a specific role
    /// </summary>
    [HttpGet("has-role/{role}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    [ProducesResponseType(401)]
    public IActionResult HasRole(string role)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Unauthorized(ApiResponse<bool>.FailureResponse("User is not authenticated"));
            }

            var hasRole = _currentUserService.IsInRole(role);
            var response = ApiResponse<bool>.SuccessResponse(hasRole, $"Role check completed");
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking user role");
            return StatusCode(500, ApiResponse<bool>.FailureResponse("Failed to check user role"));
        }
    }

    /// <summary>
    /// Update current user's language preference
    /// </summary>
    [HttpPut("language")]
    [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> UpdateLanguagePreference([FromBody] UpdateLanguagePreferenceDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<bool>.FailureResponse("Invalid request data"));
            }

            if (string.IsNullOrWhiteSpace(dto.Language) || (dto.Language != "ar" && dto.Language != "en"))
            {
                return BadRequest(ApiResponse<bool>.FailureResponse("Language must be either 'ar' or 'en'"));
            }

            var result = await _currentUserService.UpdateLanguagePreferenceAsync(dto, cancellationToken);
            
            if (result)
            {
                var response = ApiResponse<bool>.SuccessResponse(true, "Language preference updated successfully");
                response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
                return Ok(response);
            }
            else
            {
                return StatusCode(500, ApiResponse<bool>.FailureResponse("Failed to update language preference"));
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt to update language preference");
            return Unauthorized(ApiResponse<bool>.FailureResponse("User is not authenticated"));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid language preference update request");
            return BadRequest(ApiResponse<bool>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating language preference");
            return StatusCode(500, ApiResponse<bool>.FailureResponse("Failed to update language preference"));
        }
    }
}
