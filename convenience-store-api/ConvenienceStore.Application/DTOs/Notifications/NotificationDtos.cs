namespace ConvenienceStore.Application.DTOs.Notifications;

public class NotificationDto
{
    public int NotificationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public char IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}

public class CreateNotificationDto
{
    public string UserType { get; set; } = "CUSTOMER";
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "INFO";
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
}

public class NotificationCountDto
{
    public int Total { get; set; }
    public int Unread { get; set; }
}
