using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Wishlists;

namespace ConvenienceStore.Application.Interfaces;

public interface IWishlistService
{
    Task<ApiResponse<List<WishlistDto>>> GetByCustomerAsync(int customerId, int? storeId = null);
    Task<ApiResponse<WishlistDto>> AddAsync(int customerId, int productId);
    Task<ApiResponse<bool>> RemoveAsync(int customerId, int productId);
    Task<ApiResponse<bool>> IsInWishlistAsync(int customerId, int productId);
}
