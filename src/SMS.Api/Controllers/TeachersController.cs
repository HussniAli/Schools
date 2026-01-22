using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Teachers;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/teachers")]
[Authorize]
public class TeachersController : ControllerBase
{
    private readonly ITeacherService _service;
    private readonly ILogger<TeachersController> _logger;

    public TeachersController(
        ITeacherService service,
        ILogger<TeachersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of teachers
    /// </summary>
    [HttpGet("paged")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<TeacherListItemDto>>), 200)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var paginationParams = new PaginationParams
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var result = await _service.GetPagedAsync(paginationParams, cancellationToken);
            var response = ApiResponse<PagedResult<TeacherListItemDto>>.SuccessResponse(result, "Teachers loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading teachers");
            return StatusCode(500, ApiResponse<PagedResult<TeacherListItemDto>>.FailureResponse("Failed to load teachers"));
        }
    }

    /// <summary>
    /// Get teacher by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TeacherDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<TeacherDetailsDto>.FailureResponse("Teacher not found"));
            }
            var response = ApiResponse<TeacherDetailsDto>.SuccessResponse(result, "Teacher loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading teacher {Id}", id);
            return StatusCode(500, ApiResponse<TeacherDetailsDto>.FailureResponse("Failed to load teacher"));
        }
    }

    /// <summary>
    /// Add or edit teacher (if Id=0 create, else update)
    /// </summary>
    [HttpPost("add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Upsert([FromBody] TeacherUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid model", errors));
            }

            var userId = User.Identity?.Name ?? "System";
            var result = await _service.UpsertAsync(dto, userId, cancellationToken);
            var response = ApiResponse<object>.SuccessResponse(
                new { id = result },
                dto.Id.HasValue ? "Teacher updated successfully" : "Teacher created successfully"
            );
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation while saving teacher");
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving teacher");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to save teacher"));
        }
    }

    /// <summary>
    /// Delete teacher (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deletedBy = User.Identity?.Name ?? "System";
            var deleted = await _service.DeleteAsync(id, deletedBy, cancellationToken);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Teacher not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Teacher deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting teacher {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete teacher"));
        }
    }

    /// <summary>
    /// Get teachers lookup (for dropdowns)
    /// </summary>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<TeacherLookupDto>>), 200)]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetLookupAsync(cancellationToken);
            var response = ApiResponse<List<TeacherLookupDto>>.SuccessResponse(result, "Teachers lookup loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading teachers lookup");
            return StatusCode(500, ApiResponse<List<TeacherLookupDto>>.FailureResponse("Failed to load teachers lookup"));
        }
    }

    /// <summary>
    /// Upload teacher photo
    /// </summary>
    [HttpPost("{id}/photo")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file, CancellationToken cancellationToken)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("No file uploaded"));
            }

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid file type. Only images are allowed."));
            }

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("File size exceeds 5MB limit"));
            }

            using var stream = file.OpenReadStream();
            var photoUrl = await _service.UploadPhotoAsync(id, stream, file.FileName, cancellationToken);
            
            var response = ApiResponse<object>.SuccessResponse(
                new { photoUrl },
                "Photo uploaded successfully"
            );
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation while uploading photo");
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading photo for teacher {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to upload photo"));
        }
    }
}
