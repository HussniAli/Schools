namespace SMS.Application.DTOs.Users;

/// <summary>
/// Summary of active users by role/type
/// </summary>
public class UsersSummaryDto
{
    public int Parents { get; set; }
    public int Teachers { get; set; }
    public int Students { get; set; }
    public int Admins { get; set; }
    public int Managers { get; set; }
    public int Counselors { get; set; }
}
