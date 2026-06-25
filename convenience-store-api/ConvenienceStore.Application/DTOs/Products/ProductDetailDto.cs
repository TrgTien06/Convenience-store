namespace ConvenienceStore.Application.DTOs.Products;

public class ProductDetailDto
{
    public int ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal? DiscountPct { get; set; }
    public string? Unit { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal AvailableQty { get; set; }
    public bool InStock { get; set; }
    public bool IsOnSale { get; set; }
    public List<ProductDto> RelatedProducts { get; set; } = new();
}
