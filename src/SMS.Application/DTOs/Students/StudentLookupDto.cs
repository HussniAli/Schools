namespace SMS.Application.DTOs.Students;

/// <summary>
/// Student lookup DTO (for dropdowns)
/// </summary>
public class StudentLookupDto
{
    public int Id { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}
