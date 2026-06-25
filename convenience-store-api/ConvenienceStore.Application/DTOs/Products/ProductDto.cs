namespace ConvenienceStore.Application.DTOs.Products;

public class ProductDto
{
    public int ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal? DiscountPct { get; set; }
    public string? Unit { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public char IsActive { get; set; } = 'Y';
    public bool InStock { get; set; }
    public bool IsOnSale { get; set; }
}