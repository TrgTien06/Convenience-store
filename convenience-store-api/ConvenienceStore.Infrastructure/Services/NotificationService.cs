using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Notifications;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _context;

    public NotificationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<NotificationDto>>> GetByUserAsync(
        string userType, int userId, int page = 1, int pageSize = 20)
    {
        var notifications = await _context.Notifications
            .Where(n => n.UserType == userType && n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new NotificationDto
            {
                NotificationId = n.NotificationId,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                ReferenceType = n.ReferenceType,
                ReferenceId = n.ReferenceId,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                ReadAt = n.ReadAt
            })
            .ToListAsync();

        return ApiResponse<List<NotificationDto>>.Ok(notifications);
    }

    public async Task<ApiResponse<NotificationCountDto>> GetCountAsync(string userType, int userId)
    {
        var total = await _context.Notifications
            .CountAsync(n => n.UserType == userType && n.UserId == userId);
        var unread = await _context.Notifications
            .CountAsync(n => n.UserType == userType && n.UserId == userId && n.IsRead == 'N');

        return ApiResponse<NotificationCountDto>.Ok(new NotificationCountDto
        {
            Total = total,
            Unread = unread
        });
    }

    public async Task<ApiResponse<bool>> MarkAsReadAsync(int notificationId, int userId)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.NotificationId == notificationId && n.UserId == userId);

        if (notification == null)
            return ApiResponse<bool>.Fail("Không tìm thấy thông báo");

        notification.IsRead = 'Y';
        notification.ReadAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<bool>> MarkAllAsReadAsync(string userType, int userId)
    {
        var unread = await _context.Notifications
            .Where(n => n.UserType == userType && n.UserId == userId && n.IsRead == 'N')
            .ToListAsync();

        foreach (var n in unread)
        {
            n.IsRead = 'Y';
            n.ReadAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, $"Đã đọc {unread.Count} thông báo");
    }

    public async Task CreateAsync(CreateNotificationDto dto)
    {
        _context.Notifications.Add(new Notification
        {
            UserType = dto.UserType,
            UserId = dto.UserId,
            Title = dto.Title,
            Message = dto.Message,
            Type = dto.Type,
            ReferenceType = dto.ReferenceType,
            ReferenceId = dto.ReferenceId,
            IsRead = 'N',
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    public async Task NotifyOrderStatusChanged(int customerId, int orderId, string newStatus)
    {
        var statusLabels = new Dictionary<string, string>
        {
            { "CONFIRMED", "đã được xác nhận" },
            { "PREPARING", "đang được chuẩn bị" },
            { "READY", "đã sẵn sàng" },
            { "DELIVERING", "đang được giao" },
            { "COMPLETED", "đã hoàn thành" },
            { "CANCELLED", "đã bị hủy" }
        };

        var statusText = statusLabels.GetValueOrDefault(newStatus, newStatus);

        await CreateAsync(new CreateNotificationDto
        {
            UserType = "CUSTOMER",
            UserId = customerId,
            Title = "Cập nhật đơn hàng",
            Message = $"Đơn hàng #{orderId} {statusText}",
            Type = "ORDER",
            ReferenceType = "ORDER",
            ReferenceId = orderId
        });
    }

    public async Task NotifyNewFlashSale(int productId, int storeId, decimal discountPct)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return;

        // Notify customers who have this product in wishlist
        var wishlistCustomers = await _context.Wishlists
            .Where(w => w.ProductId == productId)
            .Select(w => w.CustomerId)
            .Distinct()
            .ToListAsync();

        foreach (var customerId in wishlistCustomers)
        {
            await CreateAsync(new CreateNotificationDto
            {
                UserType = "CUSTOMER",
                UserId = customerId,
                Title = "🏷️ Flash Sale!",
                Message = $"Sản phẩm yêu thích \"{product.Name}\" đang giảm {discountPct}%!",
                Type = "PROMOTION",
                ReferenceType = "PRODUCT",
                ReferenceId = productId
            });
        }
    }

    public async Task NotifyLowStock(int productId, int storeId, decimal currentQty)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return;

        // Notify all MANAGER staff at the store
        var managers = await _context.Staff
            .Where(s => s.StoreId == storeId && s.IsActive == 'Y'
                && (s.Role == "MANAGER" || s.Role == "ADMIN"))
            .Select(s => s.StaffId)
            .ToListAsync();

        foreach (var staffId in managers)
        {
            await CreateAsync(new CreateNotificationDto
            {
                UserType = "STAFF",
                UserId = staffId,
                Title = "⚠️ Cảnh báo tồn kho",
                Message = $"Sản phẩm \"{product.Name}\" chỉ còn {currentQty} đơn vị tại cửa hàng #{storeId}",
                Type = "STOCK",
                ReferenceType = "PRODUCT",
                ReferenceId = productId
            });
        }
    }
}
