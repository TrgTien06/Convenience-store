using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Inventory;

namespace ConvenienceStore.Application.Interfaces;

public interface IInventoryService
{
    Task<ApiResponse<PagedResult<InventoryDto>>> GetByStoreAsync(
        int storeId, int page = 1, int pageSize = 50);
    Task<ApiResponse<List<LowStockDto>>> GetLowStockAsync(int? storeId = null);
    Task<ApiResponse<List<ExpiringLotDto>>> GetExpiringLotsAsync(int? storeId = null);
    Task<ApiResponse<InventoryDto>> GetProductStockAsync(int productId, int storeId);
    Task<ApiResponse<PagedResult<InventoryDto>>> GetAllAsync(
        int? storeId = null, int page = 1, int pageSize = 100);
}
