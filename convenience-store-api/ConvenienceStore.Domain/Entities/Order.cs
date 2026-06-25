namespace ConvenienceStore.Domain.Entities;

public class Order
{
    public int OrderId { get; set; }
    public int? CustomerId { get; set; }
    public int StoreId { get; set; }
    public string OrderType { get; set; } = "OFFLINE";
    public string Status { get; set; } = "PENDING";
    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? PaymentMethod { get; set; }
    public string PaymentStatus { get; set; } = "UNPAID";
    public int? DeliveryAddressId { get; set; }
    public string? QrCode { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    // Navigation
    public Customer? Customer { get; set; }
    public Store Store { get; set; } = null!;
    public CustomerAddress? DeliveryAddress { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
