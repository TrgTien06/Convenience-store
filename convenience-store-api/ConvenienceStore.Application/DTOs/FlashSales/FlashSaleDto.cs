namespace ConvenienceStore.Application.DTOs.FlashSales;

public class FlashSaleDto
{
    public int FlashSaleId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImage { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal DiscountPct { get; set; }
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string TriggeredBy { get; set; } = string.Empty;
    public char IsActive { get; set; } = 'Y';
}

public class CreateFlashSaleDto
{
    public int ProductId { get; set; }
    public int StoreId { get; set; }
    public decimal DiscountPct { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
