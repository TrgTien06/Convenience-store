namespace ConvenienceStore.Application.DTOs.Wishlists;

public class WishlistDto
{
    public int WishlistId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImage { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Unit { get; set; }
    public bool IsOnSale { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal? DiscountPct { get; set; }
    public DateTime CreatedAt { get; set; }
}
