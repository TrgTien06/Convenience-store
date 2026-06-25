namespace ConvenienceStore.Domain.Entities;

public class Category
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public char IsPerishable { get; set; } = 'N';
    public char AllowReturn { get; set; } = 'Y';

    // Navigation Properties
    public Category? Parent { get; set; }
    public ICollection<Category> Children { get; set; } = new List<Category>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
