using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Courses;
using SMS.Application.DTOs.Units;
using SMS.Application.DTOs.Lessons;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/courses")]
[Authorize]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _service;
    private readonly IUnitService _unitService;
    private readonly ILessonService _lessonService;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(
        ICourseService service,
        IUnitService unitService,
        ILessonService lessonService,
        ILogger<CoursesController> logger)
    {
        _service = service;
        _unitService = unitService;
        _lessonService = lessonService;
        _logger = logger;
    }

    /// <summary>
    /// Get all courses with pagination, search, and sorting
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CourseListDto>>), 200)]
    public async Task<IActionResult> GetAll(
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

            var result = await _service.GetAllAsync(paginationParams, cancellationToken);
            var response = ApiResponse<PagedResult<CourseListDto>>.SuccessResponse(result, "Courses loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading courses");
            return StatusCode(500, ApiResponse<PagedResult<CourseListDto>>.FailureResponse("Failed to load courses"));
        }
    }

    /// <summary>
    /// Get course by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CourseListDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<CourseListDto>.FailureResponse("Course not found"));
            }
            var response = ApiResponse<CourseListDto>.SuccessResponse(result, "Course loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading course {Id}", id);
            return StatusCode(500, ApiResponse<CourseListDto>.FailureResponse("Failed to load course"));
        }
    }

    /// <summary>
    /// Get course details with units and lessons
    /// </summary>
    [HttpGet("{id}/details")]
    [ProducesResponseType(typeof(ApiResponse<CourseDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetDetails(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetDetailsByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<CourseDetailsDto>.FailureResponse("Course not found"));
            }
            var response = ApiResponse<CourseDetailsDto>.SuccessResponse(result, "Course details loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading course details {Id}", id);
            return StatusCode(500, ApiResponse<CourseDetailsDto>.FailureResponse("Failed to load course details"));
        }
    }

    /// <summary>
    /// Create a new course
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CourseListDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateCourseDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<CourseListDto>.FailureResponse("Invalid model",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var createdBy = User.Identity?.Name ?? "System";
            var result = await _service.CreateAsync(dto, createdBy, cancellationToken);
            var response = ApiResponse<CourseListDto>.SuccessResponse(result, "Course created successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error creating course");
            return BadRequest(ApiResponse<CourseListDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating course");
            return StatusCode(500, ApiResponse<CourseListDto>.FailureResponse("Failed to create course"));
        }
    }

    /// <summary>
    /// Update an existing course
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CourseListDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<CourseListDto>.FailureResponse("ID mismatch"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<CourseListDto>.FailureResponse("Invalid model",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var modifiedBy = User.Identity?.Name ?? "System";
            var result = await _service.UpdateAsync(dto, modifiedBy, cancellationToken);
            var response = ApiResponse<CourseListDto>.SuccessResponse(result, "Course updated successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error updating course {Id}", id);
            if (ex.Message.Contains("not found"))
            {
                return NotFound(ApiResponse<CourseListDto>.FailureResponse(ex.Message));
            }
            return BadRequest(ApiResponse<CourseListDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating course {Id}", id);
            return StatusCode(500, ApiResponse<CourseListDto>.FailureResponse("Failed to update course"));
        }
    }

    /// <summary>
    /// Delete a course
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
                return NotFound(ApiResponse<object>.FailureResponse("Course not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Course deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting course {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete course"));
        }
    }

    /// <summary>
    /// Get courses lookup (for dropdowns)
    /// </summary>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<CourseLookupDto>>), 200)]
    public async Task<IActionResult> GetLookup(
        [FromQuery] int? gradeId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            List<CourseLookupDto> result;
            if (gradeId.HasValue)
            {
                result = await _service.GetLookupByGradeAsync(gradeId.Value, cancellationToken);
            }
            else
            {
                result = await _service.GetLookupAsync(cancellationToken);
            }
            
            var response = ApiResponse<List<CourseLookupDto>>.SuccessResponse(result, "Courses lookup loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading courses lookup");
            return StatusCode(500, ApiResponse<List<CourseLookupDto>>.FailureResponse("Failed to load courses lookup"));
        }
    }

    /// <summary>
    /// Add or edit unit (if Id is null, create, else update)
    /// </summary>
    [HttpPost("units/add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> UpsertUnit([FromBody] UnitUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid model"));
            }

            var createdBy = User.Identity?.Name ?? "System";
            var result = await _unitService.UpsertAsync(dto, createdBy, cancellationToken);
            var response = ApiResponse<object>.SuccessResponse(
                new { id = result },
                dto.Id.HasValue ? "Unit updated successfully" : "Unit created successfully"
            );
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error saving unit");
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving unit");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to save unit"));
        }
    }

    /// <summary>
    /// Delete unit
    /// </summary>
    [HttpDelete("units/{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> DeleteUnit(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deletedBy = User.Identity?.Name ?? "System";
            var deleted = await _unitService.DeleteAsync(id, deletedBy, cancellationToken);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Unit not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Unit deleted successfully"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error deleting unit {Id}", id);
            return Conflict(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting unit {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete unit"));
        }
    }

    /// <summary>
    /// Add or edit lesson (if Id is null, create, else update)
    /// </summary>
    [HttpPost("lessons/add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> UpsertLesson([FromBody] LessonUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid model"));
            }

            var createdBy = User.Identity?.Name ?? "System";
            var result = await _lessonService.UpsertAsync(dto, createdBy, cancellationToken);
            var response = ApiResponse<object>.SuccessResponse(
                new { id = result },
                dto.Id.HasValue ? "Lesson updated successfully" : "Lesson created successfully"
            );
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error saving lesson");
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving lesson");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to save lesson"));
        }
    }

    /// <summary>
    /// Delete lesson
    /// </summary>
    [HttpDelete("lessons/{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteLesson(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deletedBy = User.Identity?.Name ?? "System";
            var deleted = await _lessonService.DeleteAsync(id, deletedBy, cancellationToken);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Lesson not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Lesson deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting lesson {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete lesson"));
        }
    }
}
