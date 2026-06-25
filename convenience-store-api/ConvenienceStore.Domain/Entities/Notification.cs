namespace ConvenienceStore.Domain.Entities;

public class Notification
{
    public int NotificationId { get; set; }
    public string UserType { get; set; } = "CUSTOMER";  // CUSTOMER or STAFF
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "INFO";  // INFO, ORDER, PROMOTION, STOCK, SYSTEM
    public string? ReferenceType { get; set; }  // ORDER, PRODUCT, FLASH_SALE, etc.
    public int? ReferenceId { get; set; }
    public char IsRead { get; set; } = 'N';
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
