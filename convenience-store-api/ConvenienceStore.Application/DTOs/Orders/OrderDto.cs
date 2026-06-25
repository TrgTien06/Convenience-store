namespace ConvenienceStore.Application.DTOs.Orders;

public class OrderDto
{
    public int OrderId { get; set; }
    public string OrderType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? PaymentMethod { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public int ItemCount { get; set; }
}
