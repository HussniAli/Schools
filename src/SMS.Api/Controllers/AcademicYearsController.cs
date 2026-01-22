using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.AcademicYears;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/academic-years")]
[Authorize]
public class AcademicYearsController : ControllerBase
{
    private readonly IAcademicYearService _academicYearService;

    public AcademicYearsController(IAcademicYearService academicYearService)
    {
        _academicYearService = academicYearService;
    }

    /// <summary>
    /// Paged list with search, filter, and sorting.
    /// </summary>
    [HttpGet("years")]
    public async Task<ActionResult<PagedResult<AcademicYearListDto>>> GetYears([FromQuery] AcademicYearListQuery query, CancellationToken cancellationToken)
    {
        var result = await _academicYearService.GetYearsAsync(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get details by id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AcademicYearDetailsDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var dto = await _academicYearService.GetByIdAsync(id, cancellationToken);
        if (dto == null)
        {
            return NotFound();
        }

        return Ok(dto);
    }

    /// <summary>
    /// Create or update (Id null/0 => create, else update).
    /// </summary>
    [HttpPost("add-edit")]
    public async Task<IActionResult> AddEdit([FromBody] AcademicYearAddEditDto dto, CancellationToken cancellationToken)
    {
        var id = await _academicYearService.AddEditAsync(dto, cancellationToken);
        return Ok(new { id });
    }

    /// <summary>
    /// Minimal lookup for dropdowns.
    /// </summary>
    [HttpGet("lookup")]
    [AllowAnonymous]
    public async Task<ActionResult<List<LookupDto>>> GetLookup([FromQuery] string? searchTerm, [FromQuery] int max = 50, CancellationToken cancellationToken = default)
    {
        var items = await _academicYearService.GetLookupAsync(searchTerm, max, cancellationToken);
        return Ok(items);
    }
}
