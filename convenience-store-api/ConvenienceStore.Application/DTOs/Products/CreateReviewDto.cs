namespace ConvenienceStore.Application.DTOs.Products;

public class CreateReviewDto
{
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}