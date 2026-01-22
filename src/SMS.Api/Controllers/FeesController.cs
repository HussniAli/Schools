using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Fees;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/fees")]
[Authorize]
public class FeesController : ControllerBase
{
    private readonly IFeeService _service;
    private readonly ILogger<FeesController> _logger;

    public FeesController(
        IFeeService service,
        ILogger<FeesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get all fees with pagination, search, and sorting
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<FeeListDto>>), 200)]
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
            var response = ApiResponse<PagedResult<FeeListDto>>.SuccessResponse(result, "Fees loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading fees");
            return StatusCode(500, ApiResponse<PagedResult<FeeListDto>>.FailureResponse("Failed to load fees"));
        }
    }

    /// <summary>
    /// Get fees lookup (for dropdowns)
    /// </summary>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<FeeLookupDto>>), 200)]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetLookupAsync(cancellationToken);
            var response = ApiResponse<List<FeeLookupDto>>.SuccessResponse(result, "Fees lookup loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading fees lookup");
            return StatusCode(500, ApiResponse<List<FeeLookupDto>>.FailureResponse("Failed to load fees lookup"));
        }
    }

    /// <summary>
    /// Get fee by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<FeeDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<FeeDetailsDto>.FailureResponse("Fee not found"));
            }
            var response = ApiResponse<FeeDetailsDto>.SuccessResponse(result, "Fee loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading fee {Id}", id);
            return StatusCode(500, ApiResponse<FeeDetailsDto>.FailureResponse("Failed to load fee"));
        }
    }

    /// <summary>
    /// Create a new fee
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<FeeDetailsDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateFeeDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<FeeDetailsDto>.FailureResponse("Invalid model", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var createdBy = User.Identity?.Name ?? "System";
            var result = await _service.CreateAsync(dto, createdBy, cancellationToken);
            var response = ApiResponse<FeeDetailsDto>.SuccessResponse(result, "Fee created successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error creating fee");
            return BadRequest(ApiResponse<FeeDetailsDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating fee");
            return StatusCode(500, ApiResponse<FeeDetailsDto>.FailureResponse("Failed to create fee"));
        }
    }

    /// <summary>
    /// Update an existing fee
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<FeeDetailsDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFeeDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<FeeDetailsDto>.FailureResponse("ID mismatch"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<FeeDetailsDto>.FailureResponse("Invalid model",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var modifiedBy = User.Identity?.Name ?? "System";
            var result = await _service.UpdateAsync(dto, modifiedBy, cancellationToken);
            var response = ApiResponse<FeeDetailsDto>.SuccessResponse(result, "Fee updated successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error updating fee {Id}", id);
            if (ex.Message.Contains("not found"))
            {
                return NotFound(ApiResponse<FeeDetailsDto>.FailureResponse(ex.Message));
            }
            return BadRequest(ApiResponse<FeeDetailsDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating fee {Id}", id);
            return StatusCode(500, ApiResponse<FeeDetailsDto>.FailureResponse("Failed to update fee"));
        }
    }

    /// <summary>
    /// Delete a fee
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
                return NotFound(ApiResponse<object>.FailureResponse("Fee not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Fee deleted successfully"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Cannot delete fee {Id}: {Message}", id, ex.Message);
            return Conflict(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting fee {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete fee"));
        }
    }
}
