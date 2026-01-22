using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Schedule;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/schedule")]
[Authorize]
public class ScheduleController : ControllerBase
{
    private readonly IScheduleService _scheduleService;
    private readonly ILogger<ScheduleController> _logger;

    public ScheduleController(
        IScheduleService scheduleService,
        ILogger<ScheduleController> logger)
    {
        _scheduleService = scheduleService;
        _logger = logger;
    }

    /// <summary>
    /// Get schedule by semester ID and stage ID
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<DisplayScheduleDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetSchedule(
        [FromQuery] int semesterId,
        [FromQuery] int stageId,
        CancellationToken cancellationToken)
    {
        try
        {
            if (semesterId <= 0 || stageId <= 0)
            {
                return BadRequest(ApiResponse<DisplayScheduleDto>.FailureResponse(
                    "SemesterId and StageId are required and must be greater than 0"));
            }

            var result = await _scheduleService.GetScheduleBySemesterAndStageAsync(
                semesterId, 
                stageId, 
                cancellationToken);

            var response = ApiResponse<DisplayScheduleDto>.SuccessResponse(
                result, 
                "Schedule loaded successfully");
            
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading schedule for SemesterId: {SemesterId}, StageId: {StageId}", 
                semesterId, stageId);
            return StatusCode(500, ApiResponse<DisplayScheduleDto>.FailureResponse(
                "Failed to load schedule"));
        }
    }

    /// <summary>
    /// Get schedule by section ID and semester ID
    /// </summary>
    [HttpGet("by-section-semester")]
    [ProducesResponseType(typeof(ApiResponse<DisplayScheduleDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetScheduleBySectionAndSemester(
        [FromQuery] int sectionId,
        [FromQuery] int semesterId,
        CancellationToken cancellationToken)
    {
        try
        {
            if (sectionId <= 0 || semesterId <= 0)
            {
                return BadRequest(ApiResponse<DisplayScheduleDto>.FailureResponse(
                    "SectionId and SemesterId are required and must be greater than 0"));
            }

            var result = await _scheduleService.GetScheduleBySectionAndSemesterAsync(
                sectionId,
                semesterId,
                cancellationToken);

            var response = ApiResponse<DisplayScheduleDto>.SuccessResponse(
                result,
                "Schedule loaded successfully");

            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading schedule for SectionId: {SectionId}, SemesterId: {SemesterId}",
                sectionId, semesterId);
            return StatusCode(500, ApiResponse<DisplayScheduleDto>.FailureResponse(
                "Failed to load schedule"));
        }
    }

    /// <summary>
    /// Get list of all section schedules for a stage and semester
    /// </summary>
    [HttpGet("all-sections")]
    [ProducesResponseType(typeof(ApiResponse<List<SectionScheduleDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetAllSectionSchedules(
        [FromQuery] int stageId,
        [FromQuery] int semesterId,
        CancellationToken cancellationToken)
    {
        try
        {
            if (stageId <= 0 || semesterId <= 0)
            {
                return BadRequest(ApiResponse<List<SectionScheduleDto>>.FailureResponse(
                    "StageId and SemesterId are required and must be greater than 0"));
            }

            var result = await _scheduleService.GetAllSectionSchedulesByStageAndSemesterAsync(
                stageId,
                semesterId,
                cancellationToken);

            var response = ApiResponse<List<SectionScheduleDto>>.SuccessResponse(
                result,
                "Section schedules loaded successfully");

            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading section schedules for StageId: {StageId}, SemesterId: {SemesterId}",
                stageId, semesterId);
            return StatusCode(500, ApiResponse<List<SectionScheduleDto>>.FailureResponse(
                "Failed to load section schedules"));
        }
    }

    /// <summary>
    /// Add or edit schedule entries
    /// </summary>
    [HttpPost("add-edit")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> AddEditSchedule(
        [FromBody] AddEditScheduleRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (request == null || request.Schedules == null || request.Schedules.Count == 0)
            {
                return BadRequest(ApiResponse<object>.FailureResponse(
                    "Schedule data is required"));
            }

            // Validate all schedule entries
            foreach (var schedule in request.Schedules)
            {
                if (schedule.TimetableId <= 0 || schedule.SemesterId <= 0)
                {
                    return BadRequest(ApiResponse<object>.FailureResponse(
                        "TimetableId and SemesterId are required and must be greater than 0"));
                }
            }

            await _scheduleService.AddEditScheduleAsync(
                request.Schedules,
                cancellationToken);

            var response = ApiResponse<object>.SuccessResponse(
                null,
                "Schedule saved successfully");
            
            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving schedule");
            return StatusCode(500, ApiResponse<object>.FailureResponse(
                "Failed to save schedule"));
        }
    }
}
