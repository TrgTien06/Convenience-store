namespace ConvenienceStore.Domain.Entities;

public class Return
{
    public int ReturnId { get; set; }
    public int OrderId { get; set; }
    public int OrderItemId { get; set; }
    public int CustomerId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? ImageUrls { get; set; }
    public decimal QuantityReturn { get; set; }
    public string Status { get; set; } = "PENDING";
    public string? Resolution { get; set; }
    public decimal? RefundAmount { get; set; }
    public int? ApprovedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    // Navigation
    public Order Order { get; set; } = null!;
    public OrderItem OrderItem { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public Staff? ApprovedByStaff { get; set; }
}
