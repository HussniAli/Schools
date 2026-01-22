using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Attendance;
using SMS.Application.Interfaces;
using StudentAttendanceStatisticsDto = SMS.Application.DTOs.Attendance.StudentAttendanceStatisticsDto;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;
    private readonly ILogger<AttendanceController> _logger;

    public AttendanceController(
        IAttendanceService attendanceService,
        ILogger<AttendanceController> logger)
    {
        _attendanceService = attendanceService;
        _logger = logger;
    }

    /// <summary>
    /// Get attendance for a class on a specific date
    /// </summary>
    [HttpGet("class/{classId}/date")]
    [ProducesResponseType(typeof(ApiResponse<AttendanceHeaderDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetAttendance(
        int classId, 
        [FromQuery] DateTime date,
        [FromQuery] int? semesterId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _attendanceService.GetAttendanceAsync(classId, date, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<AttendanceHeaderDto>.FailureResponse("Attendance not found"));
            }
            
            // Filter by semesterId if provided
            if (semesterId.HasValue && result.SemesterId != semesterId.Value)
            {
                return NotFound(ApiResponse<AttendanceHeaderDto>.FailureResponse("Attendance not found for the specified semester"));
            }
            
            var response = ApiResponse<AttendanceHeaderDto>.SuccessResponse(result, "Attendance loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading attendance for class {ClassId} on {Date}", classId, date);
            return StatusCode(500, ApiResponse<AttendanceHeaderDto>.FailureResponse("Failed to load attendance"));
        }
    }

    /// <summary>
    /// Get attendance for a class within a date range
    /// </summary>
    [HttpGet("class/{classId}")]
    [ProducesResponseType(typeof(ApiResponse<List<AttendanceHeaderDto>>), 200)]
    public async Task<IActionResult> GetAttendanceByClass(
        int classId,
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _attendanceService.GetAttendanceByClassAsync(classId, fromDate, toDate, cancellationToken);
            var response = ApiResponse<List<AttendanceHeaderDto>>.SuccessResponse(result, "Attendance loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading attendance for class {ClassId}", classId);
            return StatusCode(500, ApiResponse<List<AttendanceHeaderDto>>.FailureResponse("Failed to load attendance"));
        }
    }

    /// <summary>
    /// Create attendance
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<AttendanceHeaderDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateAttendance([FromBody] CreateAttendanceDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid model", errors));
            }

            var createdBy = User.Identity?.Name ?? "System";
            var result = await _attendanceService.CreateAttendanceAsync(dto, createdBy, cancellationToken);
            var response = ApiResponse<AttendanceHeaderDto>.SuccessResponse(result, "Attendance created successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating attendance");
            return StatusCode(500, ApiResponse<AttendanceHeaderDto>.FailureResponse("Failed to create attendance"));
        }
    }

    /// <summary>
    /// Update attendance
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<AttendanceHeaderDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> UpdateAttendance(int id, [FromBody] CreateAttendanceDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<object>.FailureResponse("Invalid model", errors));
            }

            var modifiedBy = User.Identity?.Name ?? "System";
            var result = await _attendanceService.UpdateAttendanceAsync(id, dto, modifiedBy, cancellationToken);
            var response = ApiResponse<AttendanceHeaderDto>.SuccessResponse(result, "Attendance updated successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating attendance {Id}", id);
            return StatusCode(500, ApiResponse<AttendanceHeaderDto>.FailureResponse("Failed to update attendance"));
        }
    }

    /// <summary>
    /// Get attendance statistics for students in a section and semester
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(ApiResponse<List<StudentAttendanceStatisticsDto>>), 200)]
    public async Task<IActionResult> GetStudentAttendanceStatistics(
        [FromQuery] int sectionId,
        [FromQuery] int semesterId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _attendanceService.GetStudentAttendanceStatisticsAsync(sectionId, semesterId, cancellationToken);
            var response = ApiResponse<List<StudentAttendanceStatisticsDto>>.SuccessResponse(result, "Attendance statistics loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading attendance statistics for section {SectionId} and semester {SemesterId}", sectionId, semesterId);
            return StatusCode(500, ApiResponse<List<StudentAttendanceStatisticsDto>>.FailureResponse("Failed to load attendance statistics"));
        }
    }
}
