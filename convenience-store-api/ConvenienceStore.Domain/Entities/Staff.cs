namespace ConvenienceStore.Domain.Entities;

public class Staff
{
    public int StaffId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "CASHIER";
    public int? StoreId { get; set; }
    public char IsActive { get; set; } = 'Y';

    // Navigation
    public Store? Store { get; set; }
}
