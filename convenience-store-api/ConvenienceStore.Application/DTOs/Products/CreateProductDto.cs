namespace ConvenienceStore.Application.DTOs.Products;

public class CreateProductDto
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public string? Unit { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}

public class UpdateProductDto
{
    public string? Name { get; set; }
    public int? CategoryId { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public string? Unit { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public char? IsActive { get; set; }
}
