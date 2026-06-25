namespace ConvenienceStore.Domain.Entities;

public class Wishlist
{
    public int WishlistId { get; set; }
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Customer Customer { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
