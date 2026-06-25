namespace ConvenienceStore.Domain.Entities;

public class Customer
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public decimal LoyaltyPoints { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public char IsActive { get; set; } = 'Y';
    public string? Gender { get; set; }           // M, F, O
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }

    // Navigation Properties
    public ICollection<CustomerAddress> Addresses { get; set; } = new List<CustomerAddress>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
