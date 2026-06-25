namespace ConvenienceStore.Domain.Entities;

public class AuditLog
{
    public int AuditLogId { get; set; }
    public string UserType { get; set; } = string.Empty;  // CUSTOMER, STAFF, SYSTEM
    public int? UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;  // CREATE, UPDATE, DELETE, LOGIN, etc.
    public string EntityType { get; set; } = string.Empty;  // ORDER, PRODUCT, INVENTORY, etc.
    public int? EntityId { get; set; }
    public string? OldValues { get; set; }  // JSON
    public string? NewValues { get; set; }  // JSON
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
