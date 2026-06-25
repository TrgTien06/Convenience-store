using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _db.Customers
            .Select(c => new
            {
                c.CustomerId,
                c.FullName,
                c.Phone,
                c.Email,
                c.LoyaltyPoints,
                c.Gender,
                c.DateOfBirth,
                c.Address,
                c.CreatedAt,
                IsActive = c.IsActive.ToString()
            })
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(new { success = true, data = customers });
    }

    [HttpPatch("{id}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer == null)
            return NotFound(new { success = false, message = "Không tìm thấy khách hàng" });

        customer.IsActive = customer.IsActive == 'Y' ? 'N' : 'Y';
        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Đã cập nhật trạng thái", data = new { IsActive = customer.IsActive.ToString() } });
    }
}
