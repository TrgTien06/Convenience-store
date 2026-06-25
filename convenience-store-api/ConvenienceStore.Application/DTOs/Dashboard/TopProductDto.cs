namespace ConvenienceStore.Application.DTOs.Dashboard;

public class TopProductDto
{
    public int RankNo { get; set; }
    public string ProductName { get; set; } = "";
    public decimal TotalSold { get; set; }
    public decimal TotalRevenue { get; set; }
}
