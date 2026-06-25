using ConvenienceStore.Application.DTOs.Auth;
using ConvenienceStore.Application.DTOs.Common;

namespace ConvenienceStore.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> LoginCustomerAsync(LoginRequestDto request);
    Task<ApiResponse<AuthResponseDto>> LoginStaffAsync(LoginRequestDto request);
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);
    Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(string refreshToken);
    Task<ApiResponse<CustomerProfileDto>> GetProfileAsync(int customerId);
    Task<ApiResponse<CustomerProfileDto>> UpdateProfileAsync(int customerId, UpdateProfileDto request);
    Task<ApiResponse<string>> ChangePasswordAsync(int customerId, ChangePasswordDto request);
}
