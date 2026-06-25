namespace ConvenienceStore.Application.DTOs.Inventory;

public class InventoryDto
{
    public int InventoryId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal LowStockThreshold { get; set; }
    public bool IsLowStock { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class LowStockDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Threshold { get; set; }
    public decimal StockPct { get; set; }
}

public class ExpiringLotDto
{
    public int LotId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public DateTime ExpDate { get; set; }
    public decimal RemainingQty { get; set; }
    public double DaysToExpire { get; set; }
    public string Urgency { get; set; } = string.Empty;
}
