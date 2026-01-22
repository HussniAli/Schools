using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Application.DTOs.Schedule
{

    //public class DisplayScheduleStageDto
    //{
    //    public string Stage { get; set; }
    //    public List<DisplayScheduleDayDto> ScheduleDays { get; set; } = new();
    //}
    public class DisplayScheduleDto
    {
        public List<DisplayScheduleDayDto> ScheduleDays { get; set; } = new();
    }
    
    public class DisplayScheduleDayDto
    {
        public string Day { get; set; } = string.Empty;
        public List<DisplayTimetableDto> Timetable { get; set; } = new();
    }
    
    public class DisplayTimetableDto
    {
        public int Id { get; set; }
        public byte DayOfWeek { get; set; }
        public int PeriodNo { get; set; }
        public TimeOnly FromTime { get; set; }
        public TimeOnly ToTime { get; set; }
        public int? SectionId { get; set; }
        public int? TeacherId { get; set; }
        public int SemesterId { get; set; }
        public int? CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public string SectionName { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for adding or editing a schedule entry
    /// </summary>
    public class ScheduleUpsertDto
    {
        public int TimetableId { get; set; }
        public int SemesterId { get; set; }
        public int? SectionId { get; set; }
        public int? TeacherId { get; set; }
        public int? CourseId { get; set; }
    }

    /// <summary>
    /// Request DTO for adding/editing multiple schedule entries
    /// </summary>
    public class AddEditScheduleRequestDto
    {
        public List<ScheduleUpsertDto> Schedules { get; set; } = new();
    }

    /// <summary>
    /// DTO for section schedule with section information
    /// </summary>
    public class SectionScheduleDto
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public string GradeName { get; set; } = string.Empty;
        public DisplayScheduleDto Schedule { get; set; } = new();
    }

    /// <summary>
    /// DTO for teacher schedule grouped by stage
    /// </summary>
    public class DisplayScheduleStageDto
    {
        public int StageId { get; set; }
        public string StageName { get; set; } = string.Empty;
        public DisplayScheduleDto Schedule { get; set; } = new();
    }
}
