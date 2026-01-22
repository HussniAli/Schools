using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.AcademicStructure;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/academic-structure")]
[Authorize]
public class AcademicStructureController : ControllerBase
{
    private readonly IAcademicStructureService _service;
    private readonly ILogger<AcademicStructureController> _logger;

    public AcademicStructureController(
        IAcademicStructureService service,
        ILogger<AcademicStructureController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get the full academic structure tree (Stage -> Grade -> Section)
    /// </summary>
    [HttpGet("tree")]
    [ProducesResponseType(typeof(ApiResponse<AcademicStructureTreeDto>), 200)]
    public async Task<IActionResult> GetTree(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetTreeAsync(cancellationToken);
            var response = ApiResponse<AcademicStructureTreeDto>.SuccessResponse(result, "Tree loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading academic structure tree");
            return StatusCode(500, ApiResponse<AcademicStructureTreeDto>.FailureResponse("Failed to load tree"));
        }
    }
}
