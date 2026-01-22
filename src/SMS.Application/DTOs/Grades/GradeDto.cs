namespace SMS.Application.DTOs.Grades;

public class GradeDto
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public int SchoolId { get; set; }
    public string SchoolName { get; set; } = string.Empty;
}

public class CreateGradeDto
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public int Level { get; set; }
    public int SchoolId { get; set; }
}

public class UpdateGradeDto : CreateGradeDto
{
    public int Id { get; set; }
}

/// <summary>
/// Grade lookup DTO (for dropdowns)
/// </summary>
public class GradeLookupDto
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
}


