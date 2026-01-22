using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// Notification system
/// </summary>
public class Notification : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public string? NotificationType { get; set; } // Info, Warning, Alert
    public string? RelatedEntityType { get; set; }
    public int? RelatedEntityId { get; set; }
    
    // Navigation
    public virtual ApplicationUser User { get; set; } = null!;
}


