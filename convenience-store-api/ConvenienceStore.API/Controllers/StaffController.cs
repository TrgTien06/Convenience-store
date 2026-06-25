using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffController : ControllerBase
{
    private readonly AppDbContext _db;

    public StaffController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var staffList = await _db.Staff
            .Include(s => s.Store)
            .Select(s => new
            {
                s.StaffId,
                s.StoreId,
                StoreName = s.Store != null ? s.Store.Name : null,
                s.FullName,
                s.Phone,
                s.Role,
                s.Username,
                IsActive = s.IsActive.ToString()
            })
            .OrderBy(s => s.FullName)
            .ToListAsync();

        return Ok(new { success = true, data = staffList });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStaffDto dto)
    {
        // Simple mock for password hash in real app
        var staff = new Staff
        {
            StoreId = dto.StoreId,
            FullName = dto.FullName,
            Phone = dto.Phone,
            Role = dto.Role,
            Username = dto.Username,
            PasswordHash = "hashed_" + dto.Password,
            IsActive = 'Y'
        };

        _db.Staff.Add(staff);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, data = staff, message = "Thêm nhân viên thành công" });
    }

    [HttpPatch("{id}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var staff = await _db.Staff.FindAsync(id);
        if (staff == null)
            return NotFound(new { success = false, message = "Không tìm thấy nhân viên" });

        staff.IsActive = staff.IsActive == 'Y' ? 'N' : 'Y';
        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Đã cập nhật trạng thái", data = new { IsActive = staff.IsActive.ToString() } });
    }
}

public class CreateStaffDto
{
    public int? StoreId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
