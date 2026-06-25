using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Application.DTOs.Products;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(int productId)
    {
        var reviews = await _db.ProductReviews
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;

        return Ok(new
        {
            success = true,
            data = new
            {
                reviews,
                averageRating = Math.Round(avgRating, 1),
                totalReviews = reviews.Count
            }
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(new { success = false, message = "Rating phai tu 1 den 5" });

        // Check if user already reviewed this product
        var existing = await _db.ProductReviews
            .FirstOrDefaultAsync(r => r.ProductId == dto.ProductId && r.UserId == dto.UserId);

        if (existing != null)
        {
            // Update existing review
            existing.Rating = dto.Rating;
            existing.Comment = dto.Comment ?? "";
            existing.CreatedAt = DateTime.UtcNow;
        }
        else
        {
            var review = new ProductReview
            {
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                UserName = dto.UserName ?? "Khach hang",
                Rating = dto.Rating,
                Comment = dto.Comment ?? "",
                CreatedAt = DateTime.UtcNow
            };
            _db.ProductReviews.Add(review);
        }

        await _db.SaveChangesAsync();
        return Ok(new { success = true, message = "Danh gia thanh cong!" });
    }
}
