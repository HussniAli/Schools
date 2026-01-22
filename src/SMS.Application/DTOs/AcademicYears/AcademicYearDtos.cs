namespace SMS.Application.DTOs.AcademicYears;

public class AcademicYearListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrentYear { get; set; }
    public int SemestersCount { get; set; }
}

public class SemesterDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int AcademicYearId { get; set; }
}

public class AcademicYearDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrentYear { get; set; }
    public List<SemesterDto> Semesters { get; set; } = new();
}

public class AcademicYearAddEditDto
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrentYear { get; set; }
    public List<SemesterDto>? Semesters { get; set; }
}

public class LookupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class AcademicYearListQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; }
    public string? SortDir { get; set; }
    public bool? IsCurrentYear { get; set; }
}
