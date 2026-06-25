namespace ConvenienceStore.Domain.Entities;

public class CustomerAddress
{
    public int AddressId { get; set; }
    public int CustomerId { get; set; }
    public string? Label { get; set; }
    public string Street { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public decimal? Lat { get; set; }
    public decimal? Lng { get; set; }
    public char IsDefault { get; set; } = 'N';

    // Navigation
    public Customer Customer { get; set; } = null!;
}
