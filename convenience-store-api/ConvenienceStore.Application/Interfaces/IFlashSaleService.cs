using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.FlashSales;

namespace ConvenienceStore.Application.Interfaces;

public interface IFlashSaleService
{
    Task<ApiResponse<List<FlashSaleDto>>> GetActiveAsync(int? storeId = null);
    Task<ApiResponse<FlashSaleDto>> CreateManualAsync(CreateFlashSaleDto dto);
    Task<ApiResponse<bool>> DeactivateAsync(int flashSaleId);
    Task<ApiResponse<List<FlashSaleDto>>> GetAllAsync();
    Task<ApiResponse<bool>> ToggleAsync(int flashSaleId, bool activate);
    Task<ApiResponse<bool>> DeleteAsync(int flashSaleId);
}
