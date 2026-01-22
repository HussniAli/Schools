using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Schedule;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SMS.Infrastructure.Services;

public class ScheduleService : IScheduleService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILanguageService _languageService;

    public ScheduleService(
        ApplicationDbContext context, 
        IMapper mapper,
        ILanguageService languageService)
    {
        _context = context;
        _mapper = mapper;
        _languageService = languageService;
    }

    public async Task<DisplayScheduleDto> GetScheduleBySemesterAndStageAsync(
        int semesterId, 
        int stageId, 
        CancellationToken cancellationToken = default)
    {
        // Get all sections that belong to grades in the specified stage
        var sectionsInStage = await _context.Sections
            .Include(s => s.Grade)
            .Where(s => s.Grade.StageId == stageId)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        // Get schedules for the specified semester and sections in the stage
        var schedules = await _context.Schedules
            .Include(s => s.Section)
            .Include(s => s.Teacher)
                .ThenInclude(t => t.User)
            .Include(s => s.Course)
            .Include(s => s.Timetable)
            .Where(s => s.SemesterId == semesterId && 
                       s.SectionId.HasValue && 
                       sectionsInStage.Contains(s.SectionId.Value))
            .ToListAsync(cancellationToken);

        // Get timetable entries for the stage
        var timetableEntries = await _context.EducationalStageTimetables
            .Where(t => t.EducationalStageId == stageId)
            .OrderBy(t => t.DayOfWeek)
            .ThenBy(t => t.PeriodNo)
            .ToListAsync(cancellationToken);

        // Get day names from Lookup table or use CultureInfo
        var dayNames = await GetDayNamesAsync(cancellationToken);
        
        var scheduleDays = new List<DisplayScheduleDayDto>();

        foreach (var dayGroup in timetableEntries.GroupBy(t => t.DayOfWeek))
        {
            var dayOfWeek = dayGroup.Key;
            var dayName = GetDayName(dayOfWeek, dayNames);

            var timetable = dayGroup.Select(t => new DisplayTimetableDto
            {
                Id = t.Id,
                DayOfWeek = t.DayOfWeek,
                PeriodNo = t.PeriodNo,
                FromTime = t.FromTime,
                ToTime = t.ToTime,
                SemesterId = semesterId,
                // Find matching schedule for this timetable entry
                SectionId = schedules.FirstOrDefault(s => s.TimetableId == t.Id)?.SectionId,
                TeacherId = schedules.FirstOrDefault(s => s.TimetableId == t.Id)?.TeacherId,
                CourseId = schedules.FirstOrDefault(s => s.TimetableId == t.Id)?.CourseId,
                SectionName = _languageService.GetLocalizedName(
                    schedules.FirstOrDefault(s => s.TimetableId == t.Id)?.Section?.NameAr,
                    schedules.FirstOrDefault(s => s.TimetableId == t.Id)?.Section?.NameEn),
                TeacherName = schedules
                    .FirstOrDefault(s => s.TimetableId == t.Id)?.Teacher?.User?.FullName ?? string.Empty,
                CourseName = _languageService.GetLocalizedName(
                    schedules.FirstOrDefault(s => s.TimetableId == t.Id)?.Course?.BookNameAr,
                    schedules.FirstOrDefault(s => s.TimetableId == t.Id)?.Course?.BookNameEn)
            }).ToList();

            scheduleDays.Add(new DisplayScheduleDayDto
            {
                Day = dayName,
                Timetable = timetable
            });
        }

        return new DisplayScheduleDto
        {
            ScheduleDays = scheduleDays
        };
    }

    public async Task<DisplayScheduleDto> GetScheduleBySectionAndSemesterAsync(
        int sectionId,
        int semesterId,
        CancellationToken cancellationToken = default)
    {
        // Get section with grade and stage
        var section = await _context.Sections
            .Include(s => s.Grade)
                .ThenInclude(g => g.Stage)
            .FirstOrDefaultAsync(s => s.Id == sectionId, cancellationToken);

        if (section?.Grade?.StageId == null)
        {
            return new DisplayScheduleDto { ScheduleDays = new List<DisplayScheduleDayDto>() };
        }

        var stageId = section.Grade.StageId.Value;

        // Get schedules for the specified section and semester
        var schedules = await _context.Schedules
            .Include(s => s.Section)
            .Include(s => s.Teacher)
                .ThenInclude(t => t.User)
            .Include(s => s.Course)
            .Include(s => s.Timetable)
            .Where(s => s.SemesterId == semesterId &&
                       s.SectionId == sectionId &&
                       !s.IsDeleted)
            .ToListAsync(cancellationToken);

        // Get timetable entries for the stage
        var timetableEntries = await _context.EducationalStageTimetables
            .Where(t => t.EducationalStageId == stageId)
            .OrderBy(t => t.DayOfWeek)
            .ThenBy(t => t.PeriodNo)
            .ToListAsync(cancellationToken);

        // Get day names from Lookup table or use CultureInfo
        var dayNames = await GetDayNamesAsync(cancellationToken);

        var scheduleDays = new List<DisplayScheduleDayDto>();

        foreach (var dayGroup in timetableEntries.GroupBy(t => t.DayOfWeek))
        {
            var dayOfWeek = dayGroup.Key;
            var dayName = GetDayName(dayOfWeek, dayNames);

            var timetable = dayGroup.Select(t => new DisplayTimetableDto
            {
                Id = t.Id,
                DayOfWeek = t.DayOfWeek,
                PeriodNo = t.PeriodNo,
                FromTime = t.FromTime,
                ToTime = t.ToTime,
                SemesterId = semesterId,
                // Find matching schedule for this timetable entry and section
                SectionId = schedules.FirstOrDefault(s => s.TimetableId == t.Id && s.SectionId == sectionId)?.SectionId,
                TeacherId = schedules.FirstOrDefault(s => s.TimetableId == t.Id && s.SectionId == sectionId)?.TeacherId,
                CourseId = schedules.FirstOrDefault(s => s.TimetableId == t.Id && s.SectionId == sectionId)?.CourseId,
                SectionName = _languageService.GetLocalizedName(section.NameAr, section.NameEn),
                TeacherName = schedules
                    .FirstOrDefault(s => s.TimetableId == t.Id && s.SectionId == sectionId)?.Teacher?.User?.FullName ?? string.Empty,
                CourseName = _languageService.GetLocalizedName(
                    schedules.FirstOrDefault(s => s.TimetableId == t.Id && s.SectionId == sectionId)?.Course?.BookNameAr,
                    schedules.FirstOrDefault(s => s.TimetableId == t.Id && s.SectionId == sectionId)?.Course?.BookNameEn)
            }).ToList();

            scheduleDays.Add(new DisplayScheduleDayDto
            {
                Day = dayName,
                Timetable = timetable
            });
        }

        return new DisplayScheduleDto
        {
            ScheduleDays = scheduleDays
        };
    }

    public async Task<List<DisplayScheduleStageDto>> GetScheduleByTeacherAndSemesterAsync(
        int teacherId,
        int semesterId,
        CancellationToken cancellationToken = default)
    {
        // Get all schedules for the teacher in the specified semester
       
        var schedulesByStage = _context.EducationalStages.ToList();

        var stageSchedules = new List<DisplayScheduleStageDto>();
        // Get day names from Lookup table or use CultureInfo
        var dayNames = await GetDayNamesAsync(cancellationToken);

        foreach (var stageGroup in schedulesByStage)
        {
            DisplayScheduleStageDto dto = new DisplayScheduleStageDto();

            dto.StageName = _languageService.GetLocalizedName(stageGroup.NameAr, stageGroup.NameEn);
            dto.StageId = stageGroup.Id;    

            var schedules = await _context.Schedules
            .Include(s => s.Section)
            .Include(s => s.Teacher)
                .ThenInclude(t => t.User)
            .Include(s => s.Course)
            .Include(s => s.Timetable)
            .Where(s => s.SemesterId == semesterId)
            .ToListAsync(cancellationToken);


            // Get timetable entries for the stage
            var timetableEntries = await _context.EducationalStageTimetables
                .Where(t => t.EducationalStageId == stageGroup.Id)
                .OrderBy(t => t.DayOfWeek)
                .ThenBy(t => t.PeriodNo)
                .ToListAsync(cancellationToken);
            foreach (var dayGroup in timetableEntries.GroupBy(t => t.DayOfWeek))
            {
                var dayOfWeek = dayGroup.Key;
                var dayName = GetDayName(dayOfWeek, dayNames);

                var timetable = dayGroup.Select(t =>
                {
                    var matchedSchedule = schedules.FirstOrDefault(s => s.TimetableId == t.Id && s.TeacherId == teacherId );
                    return new DisplayTimetableDto
                    {
                        Id = t.Id,
                        DayOfWeek = t.DayOfWeek,
                        PeriodNo = t.PeriodNo,
                        FromTime = t.FromTime,
                        ToTime = t.ToTime,
                        SemesterId = semesterId,
                        SectionId = matchedSchedule?.SectionId,
                        TeacherId = matchedSchedule?.TeacherId,
                        CourseId = matchedSchedule?.CourseId,
                        SectionName = _languageService.GetLocalizedName(
                            matchedSchedule?.Section?.NameAr,
                            matchedSchedule?.Section?.NameEn),
                        TeacherName = matchedSchedule?.Teacher?.User?.FullName ?? string.Empty,
                        CourseName = _languageService.GetLocalizedName(
                            matchedSchedule?.Course?.BookNameAr,
                            matchedSchedule?.Course?.BookNameEn)
                    };
                }).ToList();

                dto.Schedule.ScheduleDays.Add(new DisplayScheduleDayDto
                {
                    Day = dayName,
                    Timetable = timetable
                });
            }
            stageSchedules.Add(dto);    

        }

        return stageSchedules.OrderBy(s => s.StageName).ToList();
    }

    public async Task<List<SectionScheduleDto>> GetAllSectionSchedulesByStageAndSemesterAsync(
        int stageId,
        int semesterId,
        CancellationToken cancellationToken = default)
    {
        // Get all sections in the stage with their grades
        var sections = await _context.Sections
            .Include(s => s.Grade)
            .Where(s => s.Grade.StageId == stageId && !s.IsDeleted)
            .OrderBy(s => s.Grade.NameEn)
            .ThenBy(s => s.NameEn)
            .ToListAsync(cancellationToken);

        var sectionSchedules = new List<SectionScheduleDto>();

        foreach (var section in sections)
        {
            // Get schedule for this section
            var scheduleDto = await GetScheduleBySectionAndSemesterAsync(
                section.Id,
                semesterId,
                cancellationToken);

            sectionSchedules.Add(new SectionScheduleDto
            {
                SectionId = section.Id,
                SectionName = _languageService.GetLocalizedName(section.NameAr, section.NameEn),
                GradeName = _languageService.GetLocalizedName(section.Grade.NameAr, section.Grade.NameEn),
                Schedule = scheduleDto
            });
        }

        return sectionSchedules;
    }

    public async Task AddEditScheduleAsync(
        List<ScheduleUpsertDto> schedules,
        CancellationToken cancellationToken = default)
    {
        foreach (var dto in schedules)
        {
            // Check if schedule already exists for this timetable and semester
            var existingSchedule = await _context.Schedules
                .FirstOrDefaultAsync(
                    s => s.TimetableId == dto.TimetableId && 
                         s.SemesterId == dto.SemesterId &&
                         s.SectionId == dto.SectionId &&
                         !s.IsDeleted,
                    cancellationToken);

            if (existingSchedule != null)
            {
                // Update existing schedule
                existingSchedule.SectionId = dto.SectionId;
                existingSchedule.TeacherId = dto.TeacherId;
                existingSchedule.CourseId = dto.CourseId;
                existingSchedule.ModifiedAt = DateTime.UtcNow;
            }
            else
            {
                // Create new schedule entry
                var newSchedule = new Schedule
                {
                    TimetableId = dto.TimetableId,
                    SemesterId = dto.SemesterId,
                    SectionId = dto.SectionId,
                    TeacherId = dto.TeacherId,
                    CourseId = dto.CourseId,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };

                _context.Schedules.Add(newSchedule);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Get day names from Lookup table or use CultureInfo as fallback
    /// </summary>
    private async Task<Dictionary<byte, string>> GetDayNamesAsync(CancellationToken cancellationToken = default)
    {
        var isEnglish = _languageService.IsEnglish;
        // Try to get day names from Lookup table first
        var dayLookups = await _context.Lookups
            .Where(l => l.Type == "DayOfWeek" && l.IsActive && !l.IsDeleted)
            .OrderBy(l => l.SortOrder)
            .ToListAsync(cancellationToken);

        if (dayLookups.Any())
        {
            var dayNames = new Dictionary<byte, string>();
            foreach (var lookup in dayLookups)
            {
                // Parse code as day number (0-6)
                if (byte.TryParse(lookup.Code, out var dayOfWeek))
                {
                    dayNames[dayOfWeek] = _languageService.GetLocalizedName(lookup.NameAr, lookup.NameEn);
                }
            }
            return dayNames;
        }

        // Fallback to CultureInfo for current language
        var cultureCode = isEnglish ? "en-US" : "ar-SA";
        var culture = new CultureInfo(cultureCode);
        var dayNamesFallback = new Dictionary<byte, string>();
        for (byte i = 0; i < 7; i++)
        {
            var dayOfWeekEnum = (DayOfWeek)i;
            dayNamesFallback[i] = culture.DateTimeFormat.GetDayName(dayOfWeekEnum);
        }
        return dayNamesFallback;
    }

    /// <summary>
    /// Get day name for a specific day of week
    /// </summary>
    private string GetDayName(byte dayOfWeek, Dictionary<byte, string> dayNames)
    {
        if (dayNames.TryGetValue(dayOfWeek, out var dayName))
        {
            return dayName;
        }

        // Final fallback
        var culture = new CultureInfo(_languageService.IsEnglish ? "en-US" : "ar-SA");
        var dayOfWeekEnum = (DayOfWeek)dayOfWeek;
        return culture.DateTimeFormat.GetDayName(dayOfWeekEnum);
    }
}
