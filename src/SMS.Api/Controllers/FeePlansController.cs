using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Fees;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/fee-plans")]
[Authorize]
public class FeePlansController : ControllerBase
{
    private readonly IFeePlanService _service;
    private readonly ILogger<FeePlansController> _logger;

    public FeePlansController(
        IFeePlanService service,
        ILogger<FeePlansController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get all fee plans with pagination, search, and sorting
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<FeePlanListDto>>), 200)]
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
            var response = ApiResponse<PagedResult<FeePlanListDto>>.SuccessResponse(result, "Fee plans loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading fee plans");
            return StatusCode(500, ApiResponse<PagedResult<FeePlanListDto>>.FailureResponse("Failed to load fee plans"));
        }
    }

    /// <summary>
    /// Get fee plan by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<FeePlanDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<FeePlanDetailsDto>.FailureResponse("Fee plan not found"));
            }
            var response = ApiResponse<FeePlanDetailsDto>.SuccessResponse(result, "Fee plan loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading fee plan {Id}", id);
            return StatusCode(500, ApiResponse<FeePlanDetailsDto>.FailureResponse("Failed to load fee plan"));
        }
    }

    /// <summary>
    /// Get fee plan by student ID and academic year ID
    /// </summary>
    [HttpGet("student/{studentId}/academic-year/{academicYearId}")]
    [ProducesResponseType(typeof(ApiResponse<FeePlanDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetByStudentAndAcademicYear(int studentId, int academicYearId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByStudentAndAcademicYearAsync(studentId, academicYearId, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<FeePlanDetailsDto>.FailureResponse("Fee plan not found"));
            }
            var response = ApiResponse<FeePlanDetailsDto>.SuccessResponse(result, "Fee plan loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading fee plan for student {StudentId} and academic year {AcademicYearId}", studentId, academicYearId);
            return StatusCode(500, ApiResponse<FeePlanDetailsDto>.FailureResponse("Failed to load fee plan"));
        }
    }

    /// <summary>
    /// Create a new fee plan
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<FeePlanDetailsDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateFeePlanDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<FeePlanDetailsDto>.FailureResponse("Invalid model",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var createdBy = User.Identity?.Name ?? "System";
            var result = await _service.CreateAsync(dto, createdBy, cancellationToken);
            var response = ApiResponse<FeePlanDetailsDto>.SuccessResponse(result, "Fee plan created successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error creating fee plan");
            return BadRequest(ApiResponse<FeePlanDetailsDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating fee plan");
            return StatusCode(500, ApiResponse<FeePlanDetailsDto>.FailureResponse("Failed to create fee plan"));
        }
    }

    /// <summary>
    /// Update an existing fee plan
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<FeePlanDetailsDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFeePlanDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<FeePlanDetailsDto>.FailureResponse("ID mismatch"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<FeePlanDetailsDto>.FailureResponse("Invalid model",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var modifiedBy = User.Identity?.Name ?? "System";
            var result = await _service.UpdateAsync(dto, modifiedBy, cancellationToken);
            var response = ApiResponse<FeePlanDetailsDto>.SuccessResponse(result, "Fee plan updated successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error updating fee plan {Id}", id);
            if (ex.Message.Contains("not found"))
            {
                return NotFound(ApiResponse<FeePlanDetailsDto>.FailureResponse(ex.Message));
            }
            return BadRequest(ApiResponse<FeePlanDetailsDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating fee plan {Id}", id);
            return StatusCode(500, ApiResponse<FeePlanDetailsDto>.FailureResponse("Failed to update fee plan"));
        }
    }

    /// <summary>
    /// Delete a fee plan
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
                return NotFound(ApiResponse<object>.FailureResponse("Fee plan not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Fee plan deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting fee plan {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete fee plan"));
        }
    }
}
