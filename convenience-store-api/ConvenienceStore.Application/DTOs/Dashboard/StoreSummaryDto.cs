namespace ConvenienceStore.Application.DTOs.Dashboard;

public class StoreSummaryDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalCustomers { get; set; }
    public decimal AvgOrderValue { get; set; }
}
