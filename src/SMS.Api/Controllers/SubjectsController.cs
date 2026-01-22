using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Subjects;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/subjects")]
[Authorize]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectService _service;
    private readonly ILogger<SubjectsController> _logger;

    public SubjectsController(
        ISubjectService service,
        ILogger<SubjectsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get all subjects with pagination, search, and sorting
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<SubjectListDto>>), 200)]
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
            var response = ApiResponse<PagedResult<SubjectListDto>>.SuccessResponse(result, "Subjects loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading subjects");
            return StatusCode(500, ApiResponse<PagedResult<SubjectListDto>>.FailureResponse("Failed to load subjects"));
        }
    }

    /// <summary>
    /// Get subjects lookup (for dropdowns)
    /// </summary>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<SubjectLookupDto>>), 200)]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetLookupAsync(cancellationToken);
            var response = ApiResponse<List<SubjectLookupDto>>.SuccessResponse(result, "Subjects lookup loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading subjects lookup");
            return StatusCode(500, ApiResponse<List<SubjectLookupDto>>.FailureResponse("Failed to load subjects lookup"));
        }
    }

    /// <summary>
    /// Get subject by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<SubjectDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<SubjectDetailsDto>.FailureResponse("Subject not found"));
            }
            var response = ApiResponse<SubjectDetailsDto>.SuccessResponse(result, "Subject loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading subject {Id}", id);
            return StatusCode(500, ApiResponse<SubjectDetailsDto>.FailureResponse("Failed to load subject"));
        }
    }

    /// <summary>
    /// Create a new subject
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SubjectDetailsDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateSubjectDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<SubjectDetailsDto>.FailureResponse("Invalid model", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var createdBy = User.Identity?.Name ?? "System";
            var result = await _service.CreateAsync(dto, createdBy, cancellationToken);
            var response = ApiResponse<SubjectDetailsDto>.SuccessResponse(result, "Subject created successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error creating subject");
            return BadRequest(ApiResponse<SubjectDetailsDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating subject");
            return StatusCode(500, ApiResponse<SubjectDetailsDto>.FailureResponse("Failed to create subject"));
        }
    }

    /// <summary>
    /// Update an existing subject
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<SubjectDetailsDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSubjectDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<SubjectDetailsDto>.FailureResponse("ID mismatch"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<SubjectDetailsDto>.FailureResponse("Invalid model",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var modifiedBy = User.Identity?.Name ?? "System";
            var result = await _service.UpdateAsync(dto, modifiedBy, cancellationToken);
            var response = ApiResponse<SubjectDetailsDto>.SuccessResponse(result, "Subject updated successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error updating subject {Id}", id);
            if (ex.Message.Contains("not found"))
            {
                return NotFound(ApiResponse<SubjectDetailsDto>.FailureResponse(ex.Message));
            }
            return BadRequest(ApiResponse<SubjectDetailsDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating subject {Id}", id);
            return StatusCode(500, ApiResponse<SubjectDetailsDto>.FailureResponse("Failed to update subject"));
        }
    }

    /// <summary>
    /// Delete a subject
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deletedBy = User.Identity?.Name ?? "System";
            var deleted = await _service.DeleteAsync(id, deletedBy, cancellationToken);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Subject not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Subject deleted successfully"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Cannot delete subject {Id}: {Message}", id, ex.Message);
            return Conflict(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting subject {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete subject"));
        }
    }
}
