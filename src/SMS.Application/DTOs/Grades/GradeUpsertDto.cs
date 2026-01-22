namespace SMS.Application.DTOs.Grades;

public class GradeUpsertDto
{
    public int? Id { get; set; }
    public int StageId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class GradeDetailsDto
{
    public int Id { get; set; }
    public int StageId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}
