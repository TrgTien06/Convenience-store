namespace ConvenienceStore.Application.DTOs.Coupons;

public class CouponDto
{
    public int CouponId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int MaxUsage { get; set; }
    public int CurrentUsage { get; set; }
    public int? MaxUsagePerCustomer { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public char IsActive { get; set; }
    public bool IsValid { get; set; }
}

public class CreateCouponDto
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DiscountType { get; set; } = "PERCENT";
    public decimal DiscountValue { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int MaxUsage { get; set; } = 100;
    public int? MaxUsagePerCustomer { get; set; } = 1;
    public int? CategoryId { get; set; }
    public int? ProductId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class ApplyCouponDto
{
    public string Code { get; set; } = string.Empty;
    public decimal OrderTotal { get; set; }
    public List<ApplyCouponItemDto> Items { get; set; } = new();
}

public class ApplyCouponItemDto
{
    public int ProductId { get; set; }
    public int CategoryId { get; set; }
    public decimal LineTotal { get; set; }
}

public class CouponResultDto
{
    public bool IsValid { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public string CouponCode { get; set; } = string.Empty;
}
