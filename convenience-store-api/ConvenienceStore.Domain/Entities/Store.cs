namespace ConvenienceStore.Domain.Entities;

public class Store
{
    public int StoreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public decimal? Lat { get; set; }
    public decimal? Lng { get; set; }
    public string? OpenTime { get; set; }
    public string? CloseTime { get; set; }
    public char IsActive { get; set; } = 'Y';

    // Navigation Properties
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Staff> StaffMembers { get; set; } = new List<Staff>();
}