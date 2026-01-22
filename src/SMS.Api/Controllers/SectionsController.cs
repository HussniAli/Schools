using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Sections;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/sections")]
[Authorize]
public class SectionsController : ControllerBase
{
    private readonly ISectionService _service;
    private readonly ILogger<SectionsController> _logger;

    public SectionsController(
        ISectionService service,
        ILogger<SectionsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get section by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<SectionDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<SectionDto>.FailureResponse("Section not found"));
            }
            var response = ApiResponse<SectionDto>.SuccessResponse(result, "Section loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading section {Id}", id);
            return StatusCode(500, ApiResponse<SectionDto>.FailureResponse("Failed to load section"));
        }
    }

    /// <summary>
    /// Add or edit section (if Id=0 create, else update)
    /// </summary>
    [HttpPost("add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Upsert([FromBody] SectionUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid model"));
            }

            var result = await _service.UpsertAsync(dto, cancellationToken);
            var response = ApiResponse<object>.SuccessResponse(
                new { id = result },
                dto.Id.HasValue ? "Section updated successfully" : "Section created successfully"
            );
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving section");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to save section"));
        }
    }

    /// <summary>
    /// Delete section
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id, cancellationToken);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Section not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Section deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting section {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete section"));
        }
    }
}
