using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Products;

namespace ConvenienceStore.Application.Interfaces;

public interface IProductService
{
    Task<ApiResponse<PagedResult<ProductDto>>> GetAllAsync(
        int page = 1, int pageSize = 20,
        int? categoryId = null, string? keyword = null,
        int? storeId = null);
    Task<ApiResponse<ProductDetailDto>> GetByIdAsync(int productId, int storeId);
    Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto dto);
    Task<ApiResponse<ProductDto>> UpdateAsync(int productId, UpdateProductDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int productId);
    Task<ApiResponse<List<ProductDto>>> GetByCategoryAsync(int categoryId, int storeId);
}
