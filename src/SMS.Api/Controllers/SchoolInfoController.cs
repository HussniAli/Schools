using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Schools;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

/// <summary>
/// School Information Controller - Single School System
/// </summary>
[ApiController]
[Route("api")]
public class SchoolInfoController : ControllerBase
{
    private readonly ISchoolInfoService _schoolInfoService;
    private readonly ILogger<SchoolInfoController> _logger;

    public SchoolInfoController(
        ISchoolInfoService schoolInfoService,
        ILogger<SchoolInfoController> logger)
    {
        _schoolInfoService = schoolInfoService;
        _logger = logger;
    }

    /// <summary>
    /// Get school information (single record)
    /// </summary>
    [HttpGet("Getschoolinfo")]
    [AllowAnonymous] // Allow access without authentication for getting school info
    [ProducesResponseType(typeof(ApiResponse<SchoolInfoDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetSchoolInfo()
    {
        try
        {
            var schoolInfo = await _schoolInfoService.GetSchoolInfoAsync();
            
            if (schoolInfo == null)
            {
                var notFoundResponse = ApiResponse<object>.FailureResponse("School information not found. Please create it first.");
                notFoundResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<SchoolInfoDto>.SuccessResponse(schoolInfo);
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving school information");
            var errorResponse = ApiResponse<object>.FailureResponse("Error retrieving school information");
            errorResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return StatusCode(500, errorResponse);
        }
    }

    /// <summary>
    /// Create or update school information (single record)
    /// </summary>
    [HttpPost("schoolinfo")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<SchoolInfoDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<SchoolInfoDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> SaveSchoolInfo([FromBody] CreateSchoolInfoDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                var validationResponse = ApiResponse<object>.FailureResponse("Invalid data", errors);
                validationResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
                return BadRequest(validationResponse);
            }

            var (result, created) = await _schoolInfoService.SaveSchoolInfoAsync(dto);
            var response = ApiResponse<SchoolInfoDto>.SuccessResponse(result, created ? "School information created successfully" : "School information updated successfully");
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();

            if (created)
            {
                // Single record system - location points to GET endpoint
                return CreatedAtAction(nameof(GetSchoolInfo), null, response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving school information");
            var errorResponse = ApiResponse<object>.FailureResponse("Error saving school information");
            errorResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return StatusCode(500, errorResponse);
        }
    }

    /// <summary>
    /// Update school information (backward compatibility - redirects to POST)
    /// </summary>
    [HttpPut("schoolinfo/{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<SchoolInfoDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> UpdateSchoolInfo(int id, [FromBody] CreateSchoolInfoDto dto)
    {
        // For backward compatibility, redirect to SaveSchoolInfo
        return await SaveSchoolInfo(dto);
    }

    /// <summary>
    /// Upload school logo (single record)
    /// </summary>
    [HttpPost("schoolinfo/{id}/logo")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<string>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> UploadLogo(int id, IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                var badRequestResponse = ApiResponse<object>.FailureResponse("No file uploaded");
                badRequestResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
                return BadRequest(badRequestResponse);
            }

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".svg" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(extension))
            {
                var badRequestResponse = ApiResponse<object>.FailureResponse("Invalid file type. Only images are allowed.");
                badRequestResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
                return BadRequest(badRequestResponse);
            }

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
            {
                var badRequestResponse = ApiResponse<object>.FailureResponse("File size exceeds 5MB limit");
                badRequestResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
                return BadRequest(badRequestResponse);
            }

            using var stream = file.OpenReadStream();
            var logoUrl = await _schoolInfoService.UploadLogoAsync(stream, file.FileName);

            var response = ApiResponse<string>.SuccessResponse(logoUrl, "Logo uploaded successfully");
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "School information not created before logo upload");
            var notFoundResponse = ApiResponse<object>.FailureResponse(ex.Message);
            notFoundResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return BadRequest(notFoundResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading logo");
            var errorResponse = ApiResponse<object>.FailureResponse("Error uploading logo");
            errorResponse.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return StatusCode(500, errorResponse);
        }
    }
}
