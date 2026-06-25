namespace ConvenienceStore.Domain.Entities;

public class Inventory
{
    public int InventoryId { get; set; }
    public int ProductId { get; set; }
    public int StoreId { get; set; }
    public decimal Quantity { get; set; }
    public decimal LowStockThreshold { get; set; } = 5;
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product Product { get; set; } = null!;
    public Store Store { get; set; } = null!;
}
