namespace ConvenienceStore.Application.DTOs.Dashboard;

public class ProductOverviewDto
{
    public int ProductId { get; set; }
    public string Sku { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public decimal ProfitPerUnit { get; set; }
    public string Unit { get; set; } = "";
    public char IsActive { get; set; }
    public decimal TotalStock { get; set; }
    public string StockStatus { get; set; } = "";
}
