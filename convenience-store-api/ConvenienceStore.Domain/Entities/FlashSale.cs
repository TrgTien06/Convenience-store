namespace ConvenienceStore.Domain.Entities;

public class FlashSale
{
    public int FlashSaleId { get; set; }
    public int ProductId { get; set; }
    public int StoreId { get; set; }
    public decimal DiscountPct { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string TriggeredBy { get; set; } = "MANUAL";
    public int? LotId { get; set; }
    public char IsActive { get; set; } = 'Y';

    // Navigation
    public Product Product { get; set; } = null!;
    public Store Store { get; set; } = null!;
    public ProductLot? Lot { get; set; }
}
