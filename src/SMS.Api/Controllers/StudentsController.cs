using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Students;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(
        IStudentService service,
        ILogger<StudentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of students
    /// </summary>
    [HttpGet("paged")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<StudentListItemDto>>), 200)]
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
            var response = ApiResponse<PagedResult<StudentListItemDto>>.SuccessResponse(result, "Students loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading students");
            return StatusCode(500, ApiResponse<PagedResult<StudentListItemDto>>.FailureResponse("Failed to load students"));
        }
    }

    /// <summary>
    /// Get student by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<StudentDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<StudentDetailsDto>.FailureResponse("Student not found"));
            }
            var response = ApiResponse<StudentDetailsDto>.SuccessResponse(result, "Student loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading student {Id}", id);
            return StatusCode(500, ApiResponse<StudentDetailsDto>.FailureResponse("Failed to load student"));
        }
    }

    /// <summary>
    /// Add or edit student (if Id=0 create, else update)
    /// </summary>
    [HttpPost("add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Upsert([FromBody] StudentUpsertDto dto, CancellationToken cancellationToken)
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
                dto.Id.HasValue ? "Student updated successfully" : "Student created successfully"
            );
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation while saving student");
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving student");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to save student"));
        }
    }

    /// <summary>
    /// Delete student (soft delete)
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
                return NotFound(ApiResponse<object>.FailureResponse("Student not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Student deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting student {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete student"));
        }
    }

    /// <summary>
    /// Get students lookup (for dropdowns)
    /// </summary>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<StudentLookupDto>>), 200)]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetLookupAsync(cancellationToken);
            var response = ApiResponse<List<StudentLookupDto>>.SuccessResponse(result, "Students lookup loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading students lookup");
            return StatusCode(500, ApiResponse<List<StudentLookupDto>>.FailureResponse("Failed to load students lookup"));
        }
    }

    /// <summary>
    /// Upload student photo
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
            _logger.LogError(ex, "Error uploading photo for student {Id}", id);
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

    /// <summary>
    /// Get religions lookup
    /// </summary>
    [HttpGet("lookups/religions")]
    [ProducesResponseType(typeof(ApiResponse<List<LookupDto>>), 200)]
    public async Task<IActionResult> GetReligions(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetReligionsAsync(cancellationToken);
            var response = ApiResponse<List<LookupDto>>.SuccessResponse(result, "Religions loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading religions");
            return StatusCode(500, ApiResponse<List<LookupDto>>.FailureResponse("Failed to load religions"));
        }
    }

    /// <summary>
    /// Get student residences lookup
    /// </summary>
    [HttpGet("lookups/student-residences")]
    [ProducesResponseType(typeof(ApiResponse<List<LookupDto>>), 200)]
    public async Task<IActionResult> GetStudentResidences(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetStudentResidencesAsync(cancellationToken);
            var response = ApiResponse<List<LookupDto>>.SuccessResponse(result, "Student residences loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading student residences");
            return StatusCode(500, ApiResponse<List<LookupDto>>.FailureResponse("Failed to load student residences"));
        }
    }

    /// <summary>
    /// Get students by section and semester
    /// </summary>
    [HttpGet("by-section-semester")]
    [ProducesResponseType(typeof(ApiResponse<List<StudentListItemDto>>), 200)]
    public async Task<IActionResult> GetBySectionAndSemester(
        [FromQuery] int sectionId,
        [FromQuery] int semesterId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetBySectionAndSemesterAsync(sectionId, semesterId, cancellationToken);
            var response = ApiResponse<List<StudentListItemDto>>.SuccessResponse(result, "Students loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading students by section {SectionId} and semester {SemesterId}", sectionId, semesterId);
            return StatusCode(500, ApiResponse<List<StudentListItemDto>>.FailureResponse("Failed to load students"));
        }
    }
}
