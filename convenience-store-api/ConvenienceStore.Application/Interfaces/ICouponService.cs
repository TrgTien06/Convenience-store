using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Coupons;

namespace ConvenienceStore.Application.Interfaces;

public interface ICouponService
{
    Task<ApiResponse<List<CouponDto>>> GetAllAsync();
    Task<ApiResponse<CouponDto>> GetByIdAsync(int couponId);
    Task<ApiResponse<CouponDto>> CreateAsync(CreateCouponDto dto);
    Task<ApiResponse<CouponDto>> UpdateAsync(int couponId, CreateCouponDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int couponId);
    Task<ApiResponse<CouponResultDto>> ValidateCouponAsync(string code, int customerId, decimal orderTotal);
    Task<ApiResponse<CouponResultDto>> ApplyCouponAsync(string code, int customerId, int orderId, decimal orderTotal);
    Task<ApiResponse<List<CouponDto>>> GetAvailableForCustomerAsync(int customerId);
}
