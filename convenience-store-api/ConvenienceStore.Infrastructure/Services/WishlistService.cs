using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Wishlists;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class WishlistService : IWishlistService
{
    private readonly AppDbContext _context;

    public WishlistService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<WishlistDto>>> GetByCustomerAsync(int customerId, int? storeId = null)
    {
        var wishlists = await _context.Wishlists
            .Include(w => w.Product)
            .Where(w => w.CustomerId == customerId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();

        var now = DateTime.Now;
        var dtos = new List<WishlistDto>();

        foreach (var w in wishlists)
        {
            var dto = new WishlistDto
            {
                WishlistId = w.WishlistId,
                ProductId = w.ProductId,
                ProductName = w.Product.Name,
                ProductImage = w.Product.ImageUrl,
                UnitPrice = w.Product.UnitPrice,
                Unit = w.Product.Unit,
                CreatedAt = w.CreatedAt
            };

            // Check flash sale
            if (storeId.HasValue)
            {
                var flashSale = await _context.FlashSales
                    .FirstOrDefaultAsync(fs =>
                        fs.ProductId == w.ProductId &&
                        fs.StoreId == storeId.Value &&
                        fs.IsActive == 'Y' &&
                        fs.StartTime <= now &&
                        fs.EndTime >= now);

                if (flashSale != null)
                {
                    dto.IsOnSale = true;
                    dto.DiscountPct = flashSale.DiscountPct;
                    dto.SalePrice = Math.Round(
                        w.Product.UnitPrice * (1 - flashSale.DiscountPct / 100), 0);
                }
            }

            dtos.Add(dto);
        }

        return ApiResponse<List<WishlistDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<WishlistDto>> AddAsync(int customerId, int productId)
    {
        var exists = await _context.Wishlists
            .AnyAsync(w => w.CustomerId == customerId && w.ProductId == productId);
        if (exists)
            return ApiResponse<WishlistDto>.Fail("Sản phẩm đã có trong danh sách yêu thích");

        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            return ApiResponse<WishlistDto>.Fail("Không tìm thấy sản phẩm");

        var wishlist = new Wishlist
        {
            CustomerId = customerId,
            ProductId = productId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Wishlists.Add(wishlist);
        await _context.SaveChangesAsync();

        return ApiResponse<WishlistDto>.Ok(new WishlistDto
        {
            WishlistId = wishlist.WishlistId,
            ProductId = product.ProductId,
            ProductName = product.Name,
            ProductImage = product.ImageUrl,
            UnitPrice = product.UnitPrice,
            Unit = product.Unit,
            CreatedAt = wishlist.CreatedAt
        }, "Đã thêm vào danh sách yêu thích");
    }

    public async Task<ApiResponse<bool>> RemoveAsync(int customerId, int productId)
    {
        var wishlist = await _context.Wishlists
            .FirstOrDefaultAsync(w => w.CustomerId == customerId && w.ProductId == productId);

        if (wishlist == null)
            return ApiResponse<bool>.Fail("Sản phẩm không có trong danh sách yêu thích");

        _context.Wishlists.Remove(wishlist);
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Đã xóa khỏi danh sách yêu thích");
    }

    public async Task<ApiResponse<bool>> IsInWishlistAsync(int customerId, int productId)
    {
        var exists = await _context.Wishlists
            .AnyAsync(w => w.CustomerId == customerId && w.ProductId == productId);
        return ApiResponse<bool>.Ok(exists);
    }
}
