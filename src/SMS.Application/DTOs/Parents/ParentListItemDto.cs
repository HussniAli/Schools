namespace SMS.Application.DTOs.Parents;

/// <summary>
/// Parent list item DTO (for paginated lists)
/// </summary>
public class ParentListItemDto
{
    public int Id { get; set; }
    public string ParentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? NationalId { get; set; }
    public string? GenderNameAr { get; set; }
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; }
}
