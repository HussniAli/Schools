using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.AcademicStructure;
using SMS.Application.DTOs.Schedule;
using SMS.Application.DTOs.Sections;
using SMS.Application.DTOs.Students;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/teacher-action")]
[Authorize(Roles = "Teacher")]
public class TeacherActionController : ControllerBase
{
    private readonly IScheduleService _scheduleService;
    private readonly ISectionService _sectionService;
    private readonly IStudentService _studentService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISchoolInfoService _schoolInfoService;
    private readonly ILogger<TeacherActionController> _logger;

    public TeacherActionController(
        IScheduleService scheduleService,
        ISectionService sectionService,
        IStudentService studentService,
        ICurrentUserService currentUserService,
        ISchoolInfoService schoolInfoService,
        ILogger<TeacherActionController> logger)
    {
        _scheduleService = scheduleService;
        _sectionService = sectionService;
        _studentService = studentService;
        _currentUserService = currentUserService;
        _schoolInfoService = schoolInfoService;
        _logger = logger;
    }

    /// <summary>
    /// Get current teacher's schedule for the current semester
    /// </summary>
    [HttpGet("my-schedule")]
    [ProducesResponseType(typeof(ApiResponse<List<DisplayScheduleStageDto>>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetMySchedule(CancellationToken cancellationToken)
    {
        try
        {
            // Get current semester ID from school info
            var semesterId = await _schoolInfoService.GetCurrentSemesterIdAsync(cancellationToken);
            
            if (semesterId == null || semesterId <= 0)
            {
                return BadRequest(ApiResponse<List<DisplayScheduleStageDto>>.FailureResponse(
                    "Current semester is not set in school settings"));
            }

            // Get current teacher ID from authenticated user
            var teacherId = await _currentUserService.GetCurrentTeacherIdAsync(cancellationToken);
            
            if (teacherId == null)
            {
                _logger.LogWarning("Teacher ID not found for user");
                return StatusCode(403, ApiResponse<List<DisplayScheduleStageDto>>.FailureResponse(
                    "Teacher profile not found"));
            }

            var result = await _scheduleService.GetScheduleByTeacherAndSemesterAsync(
                teacherId.Value,
                semesterId.Value,
                cancellationToken);

            var response = ApiResponse<List<DisplayScheduleStageDto>>.SuccessResponse(
                result,
                "Schedule loaded successfully");

            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading teacher schedule");
            return StatusCode(500, ApiResponse<List<DisplayScheduleStageDto>>.FailureResponse(
                "Failed to load schedule"));
        }
    }

    /// <summary>
    /// Get specific teacher's schedule for current semester (Admin can access any teacher)
    /// </summary>
    [HttpGet("by-teacher")]
    [Authorize(Roles = "Teacher,Admin")]
    [ProducesResponseType(typeof(ApiResponse<List<DisplayScheduleStageDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetTeacherSchedule(
        [FromQuery] int teacherId,
        CancellationToken cancellationToken)
    {
        try
        {
            if (teacherId <= 0)
            {
                return BadRequest(ApiResponse<List<DisplayScheduleStageDto>>.FailureResponse(
                    "TeacherId is required and must be greater than 0"));
            }

            // If user is a teacher, verify they can only access their own schedule
            if (User.IsInRole("Teacher") && !User.IsInRole("Admin"))
            {
                var currentTeacherId = await _currentUserService.GetCurrentTeacherIdAsync(cancellationToken);
                if (currentTeacherId != teacherId)
                {
                    _logger.LogWarning("Teacher {TeacherId} attempted to access schedule of teacher {RequestedTeacherId}", 
                        currentTeacherId, teacherId);
                    return StatusCode(403, ApiResponse<List<DisplayScheduleStageDto>>.FailureResponse(
                        "You can only access your own schedule"));
                }
            }

            // Get current semester ID from school info
            var semesterId = await _schoolInfoService.GetCurrentSemesterIdAsync(cancellationToken);
            
            if (semesterId == null || semesterId <= 0)
            {
                return BadRequest(ApiResponse<List<DisplayScheduleStageDto>>.FailureResponse(
                    "Current semester is not set in school settings"));
            }

            var result = await _scheduleService.GetScheduleByTeacherAndSemesterAsync(
                teacherId,
                semesterId.Value,
                cancellationToken);

            var response = ApiResponse<List<DisplayScheduleStageDto>>.SuccessResponse(
                result,
                "Teacher schedule loaded successfully");

            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading schedule for TeacherId: {TeacherId}",
                teacherId);
            return StatusCode(500, ApiResponse<List<DisplayScheduleStageDto>>.FailureResponse(
                "Failed to load teacher schedule"));
        }
    }

    /// <summary>
    /// Get current teacher's sections for current semester grouped by stage and grade (tree structure)
    /// </summary>
    [HttpGet("sections")]
    [ProducesResponseType(typeof(ApiResponse<AcademicStructureTreeDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetMyClassSections(CancellationToken cancellationToken)
    {
        try
        {
            // Get current semester ID from school info
            var semesterId = await _schoolInfoService.GetCurrentSemesterIdAsync(cancellationToken);
            
            if (semesterId == null || semesterId <= 0)
            {
                return BadRequest(ApiResponse<AcademicStructureTreeDto>.FailureResponse(
                    "Current semester is not set in school settings"));
            }

            // Get current teacher's ID
            var teacherId = await _currentUserService.GetCurrentTeacherIdAsync(cancellationToken);
            
            if (teacherId == null)
            {
                _logger.LogWarning("Teacher ID not found for user");
                return StatusCode(403, ApiResponse<AcademicStructureTreeDto>.FailureResponse(
                    "Teacher profile not found"));
            }

            var result = await _sectionService.GetByTeacherAndSemesterAsync(
                teacherId.Value,
                semesterId.Value,
                cancellationToken);

            var response = ApiResponse<AcademicStructureTreeDto>.SuccessResponse(
                result,
                "Sections loaded successfully");

            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading teacher sections");
            return StatusCode(500, ApiResponse<AcademicStructureTreeDto>.FailureResponse(
                "Failed to load sections"));
        }
    }

    /// <summary>
    /// Get students in a section for current semester
    /// </summary>
    [HttpGet("sections/{sectionId}/students")]
    [ProducesResponseType(typeof(ApiResponse<List<StudentListItemDto>>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetSectionStudents(
        [FromRoute] int sectionId,
        CancellationToken cancellationToken)
    {
        try
        {
            if (sectionId <= 0)
            {
                return BadRequest(ApiResponse<List<StudentListItemDto>>.FailureResponse(
                    "Section ID is required and must be greater than 0"));
            }

            // Get current semester ID from school info
            var semesterId = await _schoolInfoService.GetCurrentSemesterIdAsync(cancellationToken);
            
            if (semesterId == null || semesterId <= 0)
            {
                return BadRequest(ApiResponse<List<StudentListItemDto>>.FailureResponse(
                    "Current semester is not set in school settings"));
            }

            // Get current teacher's ID
            var teacherId = await _currentUserService.GetCurrentTeacherIdAsync(cancellationToken);
            
            if (teacherId == null)
            {
                _logger.LogWarning("Teacher ID not found for user");
                return StatusCode(403, ApiResponse<List<StudentListItemDto>>.FailureResponse(
                    "Teacher profile not found"));
            }

            // Verify teacher has access to this section
            var teacherSections = await _sectionService.GetByTeacherAndSemesterAsync(
                teacherId.Value,
                semesterId.Value,
                cancellationToken);

            var hasAccess = teacherSections.Stages
                .SelectMany(s => s.Grades)
                .SelectMany(g => g.Sections)
                .Any(sec => sec.Id == sectionId);

            if (!hasAccess)
            {
                _logger.LogWarning("Teacher {TeacherId} attempted to access section {SectionId} without permission", 
                    teacherId, sectionId);
                return StatusCode(403, ApiResponse<List<StudentListItemDto>>.FailureResponse(
                    "You do not have access to this section"));
            }

            var result = await _studentService.GetBySectionAndSemesterAsync(
                sectionId,
                semesterId.Value,
                cancellationToken);

            var response = ApiResponse<List<StudentListItemDto>>.SuccessResponse(
                result,
                "Students loaded successfully");

            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading students for section {SectionId}", sectionId);
            return StatusCode(500, ApiResponse<List<StudentListItemDto>>.FailureResponse(
                "Failed to load students"));
        }
    }

    /// <summary>
    /// Get schedule for a section using current semester
    /// </summary>
    [HttpGet("sections/{sectionId}/schedule")]
    [ProducesResponseType(typeof(ApiResponse<DisplayScheduleDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetSectionSchedule(
        [FromRoute] int sectionId,
        CancellationToken cancellationToken)
    {
        try
        {
            if (sectionId <= 0)
            {
                return BadRequest(ApiResponse<DisplayScheduleDto>.FailureResponse(
                    "Section ID is required and must be greater than 0"));
            }

            // Get current semester ID from school info
            var semesterId = await _schoolInfoService.GetCurrentSemesterIdAsync(cancellationToken);
            
            if (semesterId == null || semesterId <= 0)
            {
                return BadRequest(ApiResponse<DisplayScheduleDto>.FailureResponse(
                    "Current semester is not set in school settings"));
            }

            // Get current teacher's ID
            var teacherId = await _currentUserService.GetCurrentTeacherIdAsync(cancellationToken);
            
            if (teacherId == null)
            {
                _logger.LogWarning("Teacher ID not found for user");
                return StatusCode(403, ApiResponse<DisplayScheduleDto>.FailureResponse(
                    "Teacher profile not found"));
            }

            // Verify teacher has access to this section
            var teacherSections = await _sectionService.GetByTeacherAndSemesterAsync(
                teacherId.Value,
                semesterId.Value,
                cancellationToken);

            var hasAccess = teacherSections.Stages
                .SelectMany(s => s.Grades)
                .SelectMany(g => g.Sections)
                .Any(sec => sec.Id == sectionId);

            if (!hasAccess)
            {
                _logger.LogWarning("Teacher {TeacherId} attempted to access schedule for section {SectionId} without permission", 
                    teacherId, sectionId);
                return StatusCode(403, ApiResponse<DisplayScheduleDto>.FailureResponse(
                    "You do not have access to this section's schedule"));
            }

            var result = await _scheduleService.GetScheduleBySectionAndSemesterAsync(
                sectionId,
                semesterId.Value,
                cancellationToken);

            var response = ApiResponse<DisplayScheduleDto>.SuccessResponse(
                result,
                "Schedule loaded successfully");

            response.CorrelationId = HttpContext.Items["CorrelationId"]?.ToString();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading schedule for section {SectionId}", sectionId);
            return StatusCode(500, ApiResponse<DisplayScheduleDto>.FailureResponse(
                "Failed to load schedule"));
        }
    }
}
