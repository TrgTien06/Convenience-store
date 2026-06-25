using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Dashboard;

namespace ConvenienceStore.Application.Interfaces;

public interface IDashboardService
{
    // Views
    Task<ApiResponse<List<ProductOverviewDto>>> GetProductOverviewAsync();
    Task<ApiResponse<List<CustomerOrderStatsDto>>> GetCustomerStatsAsync();
    Task<ApiResponse<List<StoreRevenueDto>>> GetStoreRevenueRankingAsync();
    Task<ApiResponse<List<ExpiringProductDto>>> GetExpiringProductsAsync(int? storeId = null);

    // Functions
    Task<ApiResponse<decimal>> GetRevenueAsync(int storeId, DateTime fromDate, DateTime toDate);
    Task<ApiResponse<int>> CalculateLoyaltyPointsAsync(decimal totalAmount);
    Task<ApiResponse<string>> CheckStockAsync(int productId, int storeId, decimal quantity);
    Task<ApiResponse<string>> GenerateOrderCodeAsync(int storeId);

    // Procedures
    Task<ApiResponse<string>> PlaceOrderAsync(int orderId);
    Task<ApiResponse<int>> AutoFlashSaleExpiryAsync(int daysBefore = 3, int discountPct = 30);
    Task<ApiResponse<string>> ProcessReturnAsync(int returnId, int staffId, string resolution);

    // Package
    Task<ApiResponse<StoreSummaryDto>> GetStoreSummaryAsync(int storeId, DateTime fromDate, DateTime toDate);
    Task<ApiResponse<List<TopProductDto>>> GetTopProductsAsync(int storeId, int topN = 5);
    Task<ApiResponse<string>> UpdateCustomerTiersAsync();
}