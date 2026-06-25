namespace ConvenienceStore.Domain.Entities;

public class CouponUsage
{
    public int CouponUsageId { get; set; }
    public int CouponId { get; set; }
    public int CustomerId { get; set; }
    public int OrderId { get; set; }
    public decimal DiscountApplied { get; set; }
    public DateTime UsedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Coupon Coupon { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public Order Order { get; set; } = null!;
}
