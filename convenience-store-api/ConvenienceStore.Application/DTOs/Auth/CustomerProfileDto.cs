namespace ConvenienceStore.Application.DTOs.Auth;

public class CustomerProfileDto
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public decimal LoyaltyPoints { get; set; }
    public char IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
