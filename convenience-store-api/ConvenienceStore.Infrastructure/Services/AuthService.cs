using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ConvenienceStore.Application.DTOs.Auth;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Domain.Interfaces;

namespace ConvenienceStore.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _config;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration config)
    {
        _unitOfWork = unitOfWork;
        _config = config;
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginCustomerAsync(LoginRequestDto request)
    {
        var customers = await _unitOfWork.Customers
            .FindAsync(c => c.Email == request.Email && c.IsActive == 'Y');
        var customer = customers.FirstOrDefault();

        if (customer == null)
            return ApiResponse<AuthResponseDto>.Fail("Email khong ton tai");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, customer.PasswordHash))
            return ApiResponse<AuthResponseDto>.Fail("Mat khau khong dung");

        var token = GenerateJwtToken(customer.CustomerId.ToString(),
            customer.FullName, "CUSTOMER");
        var refreshToken = GenerateRefreshToken();

        // Persist refresh token to database (graceful if table missing)
        try
        {
            await _unitOfWork.RefreshTokens.AddAsync(new Domain.Entities.RefreshToken
            {
                Token = refreshToken,
                UserType = "CUSTOMER",
                UserId = customer.CustomerId,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            });
            await _unitOfWork.SaveChangesAsync();
        }
        catch { /* REFRESH_TOKENS table may not exist yet */ }

        return ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
        {
            UserId = customer.CustomerId,
            FullName = customer.FullName,
            Phone = customer.Phone,
            Email = customer.Email,
            Role = "CUSTOMER",
            AccessToken = token,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(
                int.Parse(_config["JwtSettings:ExpirationInMinutes"] ?? "60"))
        });
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginStaffAsync(LoginRequestDto request)
    {
        var staffList = await _unitOfWork.Staff
            .FindAsync(s => s.Email == request.Email && s.IsActive == 'Y');
        var staff = staffList.FirstOrDefault();

        if (staff == null)
            return ApiResponse<AuthResponseDto>.Fail("Tai khoan nhan vien khong ton tai");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, staff.PasswordHash))
            return ApiResponse<AuthResponseDto>.Fail("Mat khau khong dung");

        var token = GenerateJwtToken(staff.StaffId.ToString(),
            staff.FullName, staff.Role);
        var refreshToken = GenerateRefreshToken();

        // Persist refresh token to database (graceful if table missing)
        try
        {
            await _unitOfWork.RefreshTokens.AddAsync(new Domain.Entities.RefreshToken
            {
                Token = refreshToken,
                UserType = "STAFF",
                UserId = staff.StaffId,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            });
            await _unitOfWork.SaveChangesAsync();
        }
        catch { /* REFRESH_TOKENS table may not exist yet */ }

        return ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
        {
            UserId = staff.StaffId,
            FullName = staff.FullName,
            Phone = staff.Phone,
            Email = staff.Email,
            Role = staff.Role,
            AccessToken = token,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(
                int.Parse(_config["JwtSettings:ExpirationInMinutes"] ?? "60"))
        });
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto request)
    {
        var existing = await _unitOfWork.Customers
            .FindAsync(c => c.Phone == request.Phone);
        if (existing.Any())
            return ApiResponse<AuthResponseDto>.Fail("So dien thoai da duoc dang ky");

        if (!string.IsNullOrEmpty(request.Email))
        {
            var emailExists = await _unitOfWork.Customers
                .FindAsync(c => c.Email == request.Email);
            if (emailExists.Any())
                return ApiResponse<AuthResponseDto>.Fail("Email da duoc dang ky");
        }

        var customer = new Domain.Entities.Customer
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            LoyaltyPoints = 0,
            CreatedAt = DateTime.UtcNow,
            IsActive = 'Y'
        };

        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var token = GenerateJwtToken(customer.CustomerId.ToString(),
            customer.FullName, "CUSTOMER");
        var refreshToken = GenerateRefreshToken();

        return ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
        {
            UserId = customer.CustomerId,
            FullName = customer.FullName,
            Phone = customer.Phone,
            Email = customer.Email,
            Role = "CUSTOMER",
            AccessToken = token,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(
                int.Parse(_config["JwtSettings:ExpirationInMinutes"] ?? "60"))
        }, "Dang ky thanh cong");
    }

    public async Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
    {
        var storedTokens = await _unitOfWork.RefreshTokens
            .FindAsync(rt => rt.Token == refreshToken);
        var storedToken = storedTokens.FirstOrDefault();

        if (storedToken == null)
            return ApiResponse<AuthResponseDto>.Fail("Refresh token không hợp lệ");

        if (storedToken.IsRevoked)
            return ApiResponse<AuthResponseDto>.Fail("Refresh token đã bị thu hồi");

        if (storedToken.IsExpired)
            return ApiResponse<AuthResponseDto>.Fail("Refresh token đã hết hạn");

        // Revoke old token
        storedToken.RevokedAt = DateTime.UtcNow;

        // Generate new tokens
        string fullName, role;
        if (storedToken.UserType == "CUSTOMER")
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(storedToken.UserId);
            if (customer == null)
                return ApiResponse<AuthResponseDto>.Fail("Tài khoản không tồn tại");
            fullName = customer.FullName;
            role = "CUSTOMER";
        }
        else
        {
            var staff = await _unitOfWork.Staff.GetByIdAsync(storedToken.UserId);
            if (staff == null)
                return ApiResponse<AuthResponseDto>.Fail("Tài khoản không tồn tại");
            fullName = staff.FullName;
            role = staff.Role;
        }

        var newAccessToken = GenerateJwtToken(storedToken.UserId.ToString(), fullName, role);
        var newRefreshToken = GenerateRefreshToken();

        // Store new refresh token
        storedToken.ReplacedByToken = newRefreshToken;
        var newToken = new Domain.Entities.RefreshToken
        {
            Token = newRefreshToken,
            UserType = storedToken.UserType,
            UserId = storedToken.UserId,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.RefreshTokens.AddAsync(newToken);
        _unitOfWork.RefreshTokens.Update(storedToken);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
        {
            UserId = storedToken.UserId,
            FullName = fullName,
            Role = role,
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(
                int.Parse(_config["JwtSettings:ExpirationInMinutes"] ?? "60"))
        }, "Refresh token thành công");
    }

    private string GenerateJwtToken(string userId, string fullName, string role)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["JwtSettings:SecretKey"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, fullName),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["JwtSettings:Issuer"],
            audience: _config["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.Parse(_config["JwtSettings:ExpirationInMinutes"] ?? "60")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // ===== GET PROFILE =====
    public async Task<ApiResponse<CustomerProfileDto>> GetProfileAsync(int customerId)
    {
        var customers = await _unitOfWork.Customers
            .FindAsync(c => c.CustomerId == customerId && c.IsActive == 'Y');
        var customer = customers.FirstOrDefault();

        if (customer == null)
            return ApiResponse<CustomerProfileDto>.Fail("Không tìm thấy tài khoản");

        return ApiResponse<CustomerProfileDto>.Ok(new CustomerProfileDto
        {
            CustomerId = customer.CustomerId,
            FullName = customer.FullName,
            Phone = customer.Phone,
            Email = customer.Email,
            Gender = customer.Gender,
            DateOfBirth = customer.DateOfBirth,
            Address = customer.Address,
            LoyaltyPoints = customer.LoyaltyPoints,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt
        });
    }

    // ===== UPDATE PROFILE =====
    public async Task<ApiResponse<CustomerProfileDto>> UpdateProfileAsync(int customerId, UpdateProfileDto request)
    {
        var customers = await _unitOfWork.Customers
            .FindAsync(c => c.CustomerId == customerId && c.IsActive == 'Y');
        var customer = customers.FirstOrDefault();

        if (customer == null)
            return ApiResponse<CustomerProfileDto>.Fail("Không tìm thấy tài khoản");

        // Kiểm tra trùng số điện thoại
        if (customer.Phone != request.Phone)
        {
            var phoneExists = await _unitOfWork.Customers
                .FindAsync(c => c.Phone == request.Phone && c.CustomerId != customerId);
            if (phoneExists.Any())
                return ApiResponse<CustomerProfileDto>.Fail("Số điện thoại đã được sử dụng");
        }

        // Validate gender
        if (!string.IsNullOrEmpty(request.Gender) && !new[] { "M", "F", "O" }.Contains(request.Gender))
            return ApiResponse<CustomerProfileDto>.Fail("Giới tính không hợp lệ (M/F/O)");

        // Cập nhật
        customer.FullName = request.FullName.Trim();
        customer.Phone = request.Phone.Trim();
        customer.Gender = request.Gender;
        customer.DateOfBirth = request.DateOfBirth;
        customer.Address = request.Address?.Trim();

        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<CustomerProfileDto>.Ok(new CustomerProfileDto
        {
            CustomerId = customer.CustomerId,
            FullName = customer.FullName,
            Phone = customer.Phone,
            Email = customer.Email,
            Gender = customer.Gender,
            DateOfBirth = customer.DateOfBirth,
            Address = customer.Address,
            LoyaltyPoints = customer.LoyaltyPoints,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt
        }, "Cập nhật thông tin thành công");
    }

    // ===== CHANGE PASSWORD =====
    public async Task<ApiResponse<string>> ChangePasswordAsync(int customerId, ChangePasswordDto request)
    {
        if (request.NewPassword != request.ConfirmPassword)
            return ApiResponse<string>.Fail("Mật khẩu xác nhận không khớp");

        if (request.NewPassword.Length < 6)
            return ApiResponse<string>.Fail("Mật khẩu mới phải có ít nhất 6 ký tự");

        var customers = await _unitOfWork.Customers
            .FindAsync(c => c.CustomerId == customerId && c.IsActive == 'Y');
        var customer = customers.FirstOrDefault();

        if (customer == null)
            return ApiResponse<string>.Fail("Không tìm thấy tài khoản");

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, customer.PasswordHash))
            return ApiResponse<string>.Fail("Mật khẩu hiện tại không đúng");

        customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Ok("Đổi mật khẩu thành công", "Đổi mật khẩu thành công");
    }

    private static string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
