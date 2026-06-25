using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Coupons;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class CouponService : ICouponService
{
    private readonly AppDbContext _context;

    public CouponService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<CouponDto>>> GetAllAsync()
    {
        var coupons = await _context.Coupons
            .Include(c => c.Category)
            .Include(c => c.Product)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var dtos = coupons.Select(MapToDto).ToList();
        return ApiResponse<List<CouponDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<CouponDto>> GetByIdAsync(int couponId)
    {
        var coupon = await _context.Coupons
            .Include(c => c.Category)
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.CouponId == couponId);

        if (coupon == null)
            return ApiResponse<CouponDto>.Fail("Không tìm thấy mã giảm giá");

        return ApiResponse<CouponDto>.Ok(MapToDto(coupon));
    }

    public async Task<ApiResponse<CouponDto>> CreateAsync(CreateCouponDto dto)
    {
        // Check duplicate code
        var exists = await _context.Coupons.AnyAsync(c => c.Code == dto.Code.ToUpper());
        if (exists)
            return ApiResponse<CouponDto>.Fail("Mã giảm giá đã tồn tại");

        var coupon = new Coupon
        {
            Code = dto.Code.ToUpper().Trim(),
            Description = dto.Description,
            DiscountType = dto.DiscountType,
            DiscountValue = dto.DiscountValue,
            MinOrderAmount = dto.MinOrderAmount,
            MaxDiscountAmount = dto.MaxDiscountAmount,
            MaxUsage = dto.MaxUsage,
            MaxUsagePerCustomer = dto.MaxUsagePerCustomer,
            CategoryId = dto.CategoryId,
            ProductId = dto.ProductId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            IsActive = 'Y',
            CreatedAt = DateTime.UtcNow
        };

        _context.Coupons.Add(coupon);
        await _context.SaveChangesAsync();

        return ApiResponse<CouponDto>.Ok(MapToDto(coupon), "Tạo mã giảm giá thành công");
    }

    public async Task<ApiResponse<CouponDto>> UpdateAsync(int couponId, CreateCouponDto dto)
    {
        var coupon = await _context.Coupons.FindAsync(couponId);
        if (coupon == null)
            return ApiResponse<CouponDto>.Fail("Không tìm thấy mã giảm giá");

        // Check duplicate code (exclude self)
        var exists = await _context.Coupons
            .AnyAsync(c => c.Code == dto.Code.ToUpper() && c.CouponId != couponId);
        if (exists)
            return ApiResponse<CouponDto>.Fail("Mã giảm giá đã tồn tại");

        coupon.Code = dto.Code.ToUpper().Trim();
        coupon.Description = dto.Description;
        coupon.DiscountType = dto.DiscountType;
        coupon.DiscountValue = dto.DiscountValue;
        coupon.MinOrderAmount = dto.MinOrderAmount;
        coupon.MaxDiscountAmount = dto.MaxDiscountAmount;
        coupon.MaxUsage = dto.MaxUsage;
        coupon.MaxUsagePerCustomer = dto.MaxUsagePerCustomer;
        coupon.CategoryId = dto.CategoryId;
        coupon.ProductId = dto.ProductId;
        coupon.StartDate = dto.StartDate;
        coupon.EndDate = dto.EndDate;

        await _context.SaveChangesAsync();
        return ApiResponse<CouponDto>.Ok(MapToDto(coupon), "Cập nhật mã giảm giá thành công");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int couponId)
    {
        var coupon = await _context.Coupons.FindAsync(couponId);
        if (coupon == null)
            return ApiResponse<bool>.Fail("Không tìm thấy mã giảm giá");

        coupon.IsActive = 'N';
        await _context.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Xóa mã giảm giá thành công");
    }

    public async Task<ApiResponse<CouponResultDto>> ValidateCouponAsync(
        string code, int customerId, decimal orderTotal)
    {
        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(c => c.Code == code.ToUpper() && c.IsActive == 'Y');

        if (coupon == null)
            return ApiResponse<CouponResultDto>.Ok(new CouponResultDto
            { IsValid = false, Message = "Mã giảm giá không tồn tại hoặc đã bị vô hiệu" });

        var now = DateTime.UtcNow;
        if (now < coupon.StartDate || now > coupon.EndDate)
            return ApiResponse<CouponResultDto>.Ok(new CouponResultDto
            { IsValid = false, Message = "Mã giảm giá đã hết hạn" });

        if (coupon.CurrentUsage >= coupon.MaxUsage)
            return ApiResponse<CouponResultDto>.Ok(new CouponResultDto
            { IsValid = false, Message = "Mã giảm giá đã hết lượt sử dụng" });

        if (coupon.MaxUsagePerCustomer.HasValue)
        {
            var customerUsage = await _context.CouponUsages
                .CountAsync(u => u.CouponId == coupon.CouponId && u.CustomerId == customerId);
            if (customerUsage >= coupon.MaxUsagePerCustomer.Value)
                return ApiResponse<CouponResultDto>.Ok(new CouponResultDto
                { IsValid = false, Message = "Bạn đã sử dụng hết lượt cho mã này" });
        }

        if (coupon.MinOrderAmount.HasValue && orderTotal < coupon.MinOrderAmount.Value)
            return ApiResponse<CouponResultDto>.Ok(new CouponResultDto
            { IsValid = false, Message = $"Đơn hàng tối thiểu {coupon.MinOrderAmount:N0}đ" });

        var discount = CalculateDiscount(coupon, orderTotal);

        return ApiResponse<CouponResultDto>.Ok(new CouponResultDto
        {
            IsValid = true,
            Message = "Áp dụng mã giảm giá thành công",
            DiscountAmount = discount,
            CouponCode = coupon.Code
        });
    }

    public async Task<ApiResponse<CouponResultDto>> ApplyCouponAsync(
        string code, int customerId, int orderId, decimal orderTotal)
    {
        var validation = await ValidateCouponAsync(code, customerId, orderTotal);
        if (!validation.Data!.IsValid)
            return validation;

        var coupon = await _context.Coupons.FirstAsync(c => c.Code == code.ToUpper());
        var discount = validation.Data.DiscountAmount;

        // Record usage
        _context.CouponUsages.Add(new CouponUsage
        {
            CouponId = coupon.CouponId,
            CustomerId = customerId,
            OrderId = orderId,
            DiscountApplied = discount,
            UsedAt = DateTime.UtcNow
        });

        coupon.CurrentUsage++;
        await _context.SaveChangesAsync();

        return ApiResponse<CouponResultDto>.Ok(new CouponResultDto
        {
            IsValid = true,
            Message = "Áp dụng mã giảm giá thành công",
            DiscountAmount = discount,
            CouponCode = coupon.Code
        });
    }

    public async Task<ApiResponse<List<CouponDto>>> GetAvailableForCustomerAsync(int customerId)
    {
        var now = DateTime.UtcNow;
        var coupons = await _context.Coupons
            .Include(c => c.Category)
            .Include(c => c.Product)
            .Where(c => c.IsActive == 'Y' && c.StartDate <= now && c.EndDate >= now
                && c.CurrentUsage < c.MaxUsage)
            .ToListAsync();

        // Filter by customer usage limit
        var result = new List<CouponDto>();
        foreach (var coupon in coupons)
        {
            if (coupon.MaxUsagePerCustomer.HasValue)
            {
                var used = await _context.CouponUsages
                    .CountAsync(u => u.CouponId == coupon.CouponId && u.CustomerId == customerId);
                if (used >= coupon.MaxUsagePerCustomer.Value) continue;
            }
            result.Add(MapToDto(coupon));
        }

        return ApiResponse<List<CouponDto>>.Ok(result);
    }

    private static decimal CalculateDiscount(Coupon coupon, decimal orderTotal)
    {
        decimal discount;
        if (coupon.DiscountType == "PERCENT")
        {
            discount = Math.Round(orderTotal * coupon.DiscountValue / 100, 0);
            if (coupon.MaxDiscountAmount.HasValue && discount > coupon.MaxDiscountAmount.Value)
                discount = coupon.MaxDiscountAmount.Value;
        }
        else // FIXED
        {
            discount = coupon.DiscountValue;
        }
        return Math.Min(discount, orderTotal);
    }

    private static CouponDto MapToDto(Coupon c)
    {
        var now = DateTime.UtcNow;
        return new CouponDto
        {
            CouponId = c.CouponId,
            Code = c.Code,
            Description = c.Description,
            DiscountType = c.DiscountType,
            DiscountValue = c.DiscountValue,
            MinOrderAmount = c.MinOrderAmount,
            MaxDiscountAmount = c.MaxDiscountAmount,
            MaxUsage = c.MaxUsage,
            CurrentUsage = c.CurrentUsage,
            MaxUsagePerCustomer = c.MaxUsagePerCustomer,
            CategoryId = c.CategoryId,
            CategoryName = c.Category?.Name,
            ProductId = c.ProductId,
            ProductName = c.Product?.Name,
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            IsActive = c.IsActive,
            IsValid = c.IsActive == 'Y' && c.StartDate <= now && c.EndDate >= now
                && c.CurrentUsage < c.MaxUsage
        };
    }
}
