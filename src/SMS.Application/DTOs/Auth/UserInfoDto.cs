namespace SMS.Application.DTOs.Auth;

public class UserInfoDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfilePicture { get; set; }
    public List<string> Roles { get; set; } = new();
    public string PreferredLanguage { get; set; } = "en";
    
    // Extended info
    public int? StudentId { get; set; }
    public int? TeacherId { get; set; }
}


