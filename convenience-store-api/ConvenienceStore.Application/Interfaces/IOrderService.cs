using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Orders;

namespace ConvenienceStore.Application.Interfaces;

public interface IOrderService
{
    Task<ApiResponse<OrderDetailDto>> CreateAsync(int customerId, CreateOrderDto dto);
    Task<ApiResponse<OrderDetailDto>> GetByIdAsync(int orderId);
    Task<ApiResponse<PagedResult<OrderDto>>> GetByCustomerAsync(
        int customerId, int page = 1, int pageSize = 10);
    Task<ApiResponse<PagedResult<OrderDto>>> GetByStoreAsync(
        int storeId, string? status = null, int page = 1, int pageSize = 20);
    Task<ApiResponse<OrderDetailDto>> UpdateStatusAsync(int orderId, string newStatus);
    Task<ApiResponse<bool>> CancelAsync(int orderId, int customerId);
    Task<ApiResponse<PagedResult<OrderDto>>> GetAllAsync(
        string? status = null, int page = 1, int pageSize = 50);
    Task<ApiResponse<OrderDetailDto>> GetOrderDetailAsync(int orderId, int customerId);
    Task<ApiResponse<string>> CancelOrderAsync(int orderId, int customerId);
}
