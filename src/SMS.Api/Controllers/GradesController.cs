using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Grades;
using SMS.Application.DTOs.Sections;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/grades")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly IGradeService _service;
    private readonly ISectionService _sectionService;
    private readonly ILogger<GradesController> _logger;

    public GradesController(
        IGradeService service,
        ISectionService sectionService,
        ILogger<GradesController> logger)
    {
        _service = service;
        _sectionService = sectionService;
        _logger = logger;
    }

    /// <summary>
    /// Get grade by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<GradeDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetGradeDetailsAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<GradeDetailsDto>.FailureResponse("Grade not found"));
            }
            var response = ApiResponse<GradeDetailsDto>.SuccessResponse(result, "Grade loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading grade {Id}", id);
            return StatusCode(500, ApiResponse<GradeDetailsDto>.FailureResponse("Failed to load grade"));
        }
    }

    /// <summary>
    /// Add or edit grade (if Id=0 create, else update)
    /// </summary>
    [HttpPost("add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Upsert([FromBody] GradeUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid model"));
            }

            var result = await _service.UpsertGradeAsync(dto, cancellationToken);
            var response = ApiResponse<object>.SuccessResponse(
                new { id = result },
                dto.Id.HasValue ? "Grade updated successfully" : "Grade created successfully"
            );
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving grade");
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to save grade"));
        }
    }

    /// <summary>
    /// Delete grade
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var hasSections = await _service.HasSectionsAsync(id, cancellationToken);
            if (hasSections)
            {
                return Conflict(ApiResponse<object>.FailureResponse(
                    "لا يمكن حذف الصف لأنه يحتوي على شعب."
                ));
            }

            var deleted = await _service.DeleteAsync(id, User.Identity?.Name ?? "System", cancellationToken);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Grade not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Grade deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting grade {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete grade"));
        }
    }

    /// <summary>
    /// Get sections by grade ID
    /// </summary>
    [HttpGet("{gradeId}/sections")]
    [ProducesResponseType(typeof(ApiResponse<List<SectionDto>>), 200)]
    public async Task<IActionResult> GetSectionsByGrade(int gradeId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _sectionService.GetByGradeIdAsync(gradeId, cancellationToken);
            var response = ApiResponse<List<SectionDto>>.SuccessResponse(result, "Sections loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading sections for grade {GradeId}", gradeId);
            return StatusCode(500, ApiResponse<List<SectionDto>>.FailureResponse("Failed to load sections"));
        }
    }

    /// <summary>
    /// Get grades lookup (for dropdowns)
    /// </summary>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<GradeLookupDto>>), 200)]
    public async Task<IActionResult> GetLookup([FromQuery] int? stageId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetLookupAsync(stageId, cancellationToken);
            var response = ApiResponse<List<GradeLookupDto>>.SuccessResponse(result, "Grades lookup loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading grades lookup");
            return StatusCode(500, ApiResponse<List<GradeLookupDto>>.FailureResponse("Failed to load grades lookup"));
        }
    }
}
