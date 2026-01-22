using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Parents;
using SMS.Application.DTOs.Students;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/parents")]
[Authorize]
public class ParentsController : ControllerBase
{
    private readonly IParentService _service;
    private readonly ILogger<ParentsController> _logger;

    public ParentsController(
        IParentService service,
        ILogger<ParentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of parents
    /// </summary>
    [HttpGet("paged")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ParentListItemDto>>), 200)]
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
            var response = ApiResponse<PagedResult<ParentListItemDto>>.SuccessResponse(result, "Parents loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading parents");
            return StatusCode(500, ApiResponse<PagedResult<ParentListItemDto>>.FailureResponse("Failed to load parents"));
        }
    }

    /// <summary>
    /// Get parent by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ParentDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<ParentDetailsDto>.FailureResponse("Parent not found"));
            }
            var response = ApiResponse<ParentDetailsDto>.SuccessResponse(result, "Parent loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading parent {Id}", id);
            return StatusCode(500, ApiResponse<ParentDetailsDto>.FailureResponse("Failed to load parent"));
        }
    }

    /// <summary>
    /// Add or edit parent (if Id=0 create, else update)
    /// </summary>
    [HttpPost("add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Upsert([FromBody] ParentUpsertDto dto, CancellationToken cancellationToken)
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
                dto.Id.HasValue ? "Parent updated successfully" : "Parent created successfully"
            );
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation while saving parent");
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving parent");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to save parent"));
        }
    }

    /// <summary>
    /// Delete parent (soft delete)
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
                return NotFound(ApiResponse<object>.FailureResponse("Parent not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Parent deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting parent {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete parent"));
        }
    }

    /// <summary>
    /// Get parents lookup (for dropdowns)
    /// </summary>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<ParentLookupDto>>), 200)]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetLookupAsync(cancellationToken);
            var response = ApiResponse<List<ParentLookupDto>>.SuccessResponse(result, "Parents lookup loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading parents lookup");
            return StatusCode(500, ApiResponse<List<ParentLookupDto>>.FailureResponse("Failed to load parents lookup"));
        }
    }

    /// <summary>
    /// Upload parent photo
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
            _logger.LogError(ex, "Error uploading photo for parent {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to upload photo"));
        }
    }

    /// <summary>
    /// Get genders lookup
    /// </summary>
    [HttpGet("lookups/genders")]
    [ProducesResponseType(typeof(ApiResponse<List<LookupDto>>), 200)]
    public async Task<IActionResult> GetGenders(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetGendersAsync(cancellationToken);
            var response = ApiResponse<List<LookupDto>>.SuccessResponse(result, "Genders loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading genders");
            return StatusCode(500, ApiResponse<List<LookupDto>>.FailureResponse("Failed to load genders"));
        }
    }

    /// <summary>
    /// Get nationalities lookup
    /// </summary>
    [HttpGet("lookups/nationalities")]
    [ProducesResponseType(typeof(ApiResponse<List<LookupDto>>), 200)]
    public async Task<IActionResult> GetNationalities(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetNationalitiesAsync(cancellationToken);
            var response = ApiResponse<List<LookupDto>>.SuccessResponse(result, "Nationalities loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading nationalities");
            return StatusCode(500, ApiResponse<List<LookupDto>>.FailureResponse("Failed to load nationalities"));
        }
    }

}
