using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Notifications;

namespace ConvenienceStore.Application.Interfaces;

public interface INotificationService
{
    Task<ApiResponse<List<NotificationDto>>> GetByUserAsync(string userType, int userId, int page = 1, int pageSize = 20);
    Task<ApiResponse<NotificationCountDto>> GetCountAsync(string userType, int userId);
    Task<ApiResponse<bool>> MarkAsReadAsync(int notificationId, int userId);
    Task<ApiResponse<bool>> MarkAllAsReadAsync(string userType, int userId);
    Task CreateAsync(CreateNotificationDto dto);
    Task NotifyOrderStatusChanged(int customerId, int orderId, string newStatus);
    Task NotifyNewFlashSale(int productId, int storeId, decimal discountPct);
    Task NotifyLowStock(int productId, int storeId, decimal currentQty);
}
