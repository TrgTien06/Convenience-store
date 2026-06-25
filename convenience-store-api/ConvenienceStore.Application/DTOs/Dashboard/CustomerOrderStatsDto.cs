namespace ConvenienceStore.Application.DTOs.Dashboard;

public class CustomerOrderStatsDto
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public int LoyaltyPoints { get; set; }
    public int TotalOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal TotalSpent { get; set; }
    public string CustomerTier { get; set; } = "";
}
