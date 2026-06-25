namespace ConvenienceStore.Application.DTOs.Dashboard;

public class ExpiringProductDto
{
    public int LotId { get; set; }
    public string LotNumber { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string StoreName { get; set; } = "";
    public int StoreId { get; set; }
    public DateTime ExpDate { get; set; }
    public decimal RemainingQty { get; set; }
    public int DaysUntilExpiry { get; set; }
    public string ExpiryStatus { get; set; } = "";
}
