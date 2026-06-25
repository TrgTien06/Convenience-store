namespace ConvenienceStore.Application.DTOs.Dashboard;

public class StoreRevenueDto
{
    public int RankNo { get; set; }
    public int StoreId { get; set; }
    public string StoreName { get; set; } = "";
    public string Address { get; set; } = "";
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal AvgOrderValue { get; set; }
}
