using SMS.Application.DTOs.Schedule;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SMS.Application.Interfaces
{
    public interface IScheduleService
    {
        /// <summary>
        /// Get schedule by semester ID and stage ID
        /// </summary>
        Task<DisplayScheduleDto> GetScheduleBySemesterAndStageAsync(
            int semesterId, 
            int stageId, 
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get schedule by section ID and semester ID
        /// </summary>
        Task<DisplayScheduleDto> GetScheduleBySectionAndSemesterAsync(
            int sectionId,
            int semesterId,
            CancellationToken cancellationToken = default);

    /// <summary>
    /// Get schedule by teacher ID and semester ID grouped by stage
    /// </summary>
    Task<List<DisplayScheduleStageDto>> GetScheduleByTeacherAndSemesterAsync(
        int teacherId,
        int semesterId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get list of schedules for all sections in a stage by semester ID
    /// </summary>
    Task<List<SectionScheduleDto>> GetAllSectionSchedulesByStageAndSemesterAsync(
        int stageId,
        int semesterId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Add or edit schedule entries
    /// </summary>
    Task AddEditScheduleAsync(
        List<ScheduleUpsertDto> schedules,
        CancellationToken cancellationToken = default);
}
}
