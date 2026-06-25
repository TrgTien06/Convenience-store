namespace ConvenienceStore.Domain.Entities;

public class ProductLot
{
    public int LotId { get; set; }
    public int ProductId { get; set; }
    public int StoreId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public DateTime? MfgDate { get; set; }
    public DateTime ExpDate { get; set; }
    public decimal Quantity { get; set; }
    public decimal RemainingQty { get; set; }
    public DateTime ImportDate { get; set; } = DateTime.Today;

    // Navigation
    public Product Product { get; set; } = null!;
    public Store Store { get; set; } = null!;
}
