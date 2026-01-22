namespace SMS.Application.DTOs.Parents;

/// <summary>
/// Parent lookup DTO (for dropdowns)
/// </summary>
public class ParentLookupDto
{
    public int Id { get; set; }
    public string ParentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}
