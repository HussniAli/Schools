namespace SMS.Application.DTOs.EducationalStages;

public class EducationalStageListDto
{
    public int Id { get; set; }
    public int AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int StageOrder { get; set; }
    public TimeOnly DayStart { get; set; }
    public TimeOnly DayEnd { get; set; }
    public int PeriodCount { get; set; }
    public int PeriodDurationMinutes { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<int> GradeNumbers { get; set; } = new();
}

public class EducationalStageGradeDto
{
    public int Id { get; set; }
    public int GradeNumber { get; set; }
}

public class EducationalStageWorkingDayDto
{
    public int Id { get; set; }
    public byte DayOfWeek { get; set; }
}

public class EducationalStageBreakDto
{
    public int Id { get; set; }
    public int BreakNo { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int DurationMinutes { get; set; }
}

public class EducationalStageTimetableDto
{
    public int Id { get; set; }
    public byte DayOfWeek { get; set; }
    public int PeriodNo { get; set; }
    public TimeOnly FromTime { get; set; }
    public TimeOnly ToTime { get; set; }
}

public class EducationalStageDetailsDto
{
    public int Id { get; set; }
    public int AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int StageOrder { get; set; }
    public TimeOnly DayStart { get; set; }
    public TimeOnly DayEnd { get; set; }
    public int PeriodCount { get; set; }
    public int PeriodDurationMinutes { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public List<EducationalStageGradeDto> Grades { get; set; } = new();
    public List<EducationalStageWorkingDayDto> WorkingDays { get; set; } = new();
    public List<EducationalStageBreakDto> Breaks { get; set; } = new();
    public List<EducationalStageTimetableDto> Timetable { get; set; } = new();
}

public class EducationalStageUpsertDto
{
    public int? Id { get; set; }
    public int AcademicYearId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int StageOrder { get; set; }
    public TimeOnly DayStart { get; set; }
    public TimeOnly DayEnd { get; set; }
    public int PeriodCount { get; set; }
    public int PeriodDurationMinutes { get; set; }
    public bool IsActive { get; set; } = true;
    public List<int> GradeNumbers { get; set; } = new(); // 1-12
    public List<byte> WorkingDays { get; set; } = new(); // 0-4 (Sun-Thu)
    public List<EducationalStageBreakUpsertDto> Breaks { get; set; } = new();
}

public class EducationalStageBreakUpsertDto
{
    public int? Id { get; set; }
    public int BreakNo { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int DurationMinutes { get; set; }
}

public class EducationalStageListQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public int? AcademicYearId { get; set; }
    public string? SortBy { get; set; } // NameAr, StageOrder, CreatedAt
    public string? SortDir { get; set; } // asc, desc
}

public class AcademicYearLookupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Educational Stage lookup DTO (for dropdowns)
/// </summary>
public class EducationalStageLookupDto
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public int StageOrder { get; set; }
}
