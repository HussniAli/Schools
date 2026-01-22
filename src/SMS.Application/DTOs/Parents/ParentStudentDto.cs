namespace SMS.Application.DTOs.Parents;

/// <summary>
/// DTO for parent-student relationship
/// </summary>
public class ParentStudentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string StudentFullName { get; set; } = string.Empty;
    public string? RelationshipType { get; set; }
    public bool IsPrimaryContact { get; set; }
}
