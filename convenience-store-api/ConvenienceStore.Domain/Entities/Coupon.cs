namespace ConvenienceStore.Domain.Entities;

public class Coupon
{
    public int CouponId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DiscountType { get; set; } = "PERCENT";  // PERCENT or FIXED
    public decimal DiscountValue { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int MaxUsage { get; set; } = 100;
    public int CurrentUsage { get; set; } = 0;
    public int? MaxUsagePerCustomer { get; set; } = 1;
    public int? CategoryId { get; set; }
    public int? ProductId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public char IsActive { get; set; } = 'Y';
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Category? Category { get; set; }
    public Product? Product { get; set; }
    public ICollection<CouponUsage> Usages { get; set; } = new List<CouponUsage>();
}
