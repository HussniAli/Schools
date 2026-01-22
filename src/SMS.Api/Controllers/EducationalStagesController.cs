using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.EducationalStages;
using SMS.Application.Interfaces;
using System.Security.Claims;

namespace SMS.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/educational-stages")]
[Authorize]
public class EducationalStagesController : ControllerBase
{
    private readonly IEducationalStageService _educationalStageService;
    private readonly ILogger<EducationalStagesController> _logger;

    public EducationalStagesController(
        IEducationalStageService educationalStageService,
        ILogger<EducationalStagesController> logger)
    {
        _educationalStageService = educationalStageService;
        _logger = logger;
    }

    /// <summary>
    /// Get academic years lookup for dropdown
    /// </summary>
    [HttpGet("lookup/academic-years")]
    [ProducesResponseType(typeof(List<AcademicYearLookupDto>), 200)]
    public async Task<ActionResult<List<AcademicYearLookupDto>>> GetAcademicYearLookup(CancellationToken cancellationToken)
    {
        var items = await _educationalStageService.GetAcademicYearLookupAsync(cancellationToken);
        return Ok(items);
    }

    /// <summary>
    /// Get educational stages lookup (for dropdowns)
    /// </summary>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ApiResponse<List<EducationalStageLookupDto>>), 200)]
    public async Task<ActionResult<ApiResponse<List<EducationalStageLookupDto>>>> GetLookup(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _educationalStageService.GetLookupAsync(cancellationToken);
            var response = ApiResponse<List<EducationalStageLookupDto>>.SuccessResponse(result, "Educational stages lookup loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading educational stages lookup");
            return StatusCode(500, ApiResponse<List<EducationalStageLookupDto>>.FailureResponse("Failed to load educational stages lookup"));
        }
    }

    /// <summary>
    /// Get paged list of educational stages
    /// </summary>
    [HttpGet("paged")]
    [ProducesResponseType(typeof(PagedResult<EducationalStageListDto>), 200)]
    public async Task<ActionResult<PagedResult<EducationalStageListDto>>> GetPaged([FromQuery] EducationalStageListQuery query, CancellationToken cancellationToken)
    {
        var result = await _educationalStageService.GetPagedAsync(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get educational stage details by id
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EducationalStageDetailsDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<EducationalStageDetailsDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var dto = await _educationalStageService.GetByIdAsync(id, cancellationToken);
        if (dto == null)
        {
            return NotFound();
        }
        return Ok(dto);
    }

    /// <summary>
    /// Create new educational stage
    /// </summary>
    [HttpPost("create")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] EducationalStageUpsertDto dto, CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var id = await _educationalStageService.CreateAsync(dto, userId, cancellationToken);
        return Ok(new { id });
    }

    /// <summary>
    /// Update educational stage
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Update(int id, [FromBody] EducationalStageUpsertDto dto, CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        await _educationalStageService.UpdateAsync(id, dto, userId, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Delete educational stage (soft delete)
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        await _educationalStageService.DeleteAsync(id, userId, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Generate timetable for educational stage
    /// </summary>
    [HttpPost("{id:int}/generate-timetable")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GenerateTimetable(int id, CancellationToken cancellationToken)
    {
        await _educationalStageService.GenerateTimetableAsync(id, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Export educational stage as PDF
    /// </summary>
    [HttpGet("{id:int}/export/pdf")]
    [ProducesResponseType(typeof(FileResult), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ExportPdf(int id, CancellationToken cancellationToken)
    {
        var pdfBytes = await _educationalStageService.ExportPdfAsync(id, cancellationToken);
        if (pdfBytes == null || pdfBytes.Length == 0)
        {
            return NotFound();
        }
        return File(pdfBytes, "application/pdf", $"educational-stage-{id}.pdf");
    }

    /// <summary>
    /// Export educational stage as Excel
    /// </summary>
    [HttpGet("{id:int}/export/excel")]
    [ProducesResponseType(typeof(FileResult), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ExportExcel(int id, CancellationToken cancellationToken)
    {
        var excelBytes = await _educationalStageService.ExportExcelAsync(id, cancellationToken);
        if (excelBytes == null || excelBytes.Length == 0)
        {
            return NotFound();
        }
        return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"educational-stage-{id}.xlsx");
    }
}
