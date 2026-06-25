using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReturnsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReturnsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var returns = await _db.Returns
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.ReturnId,
                r.OrderId,
                r.OrderItemId,
                r.CustomerId,
                CustomerName = r.Customer.FullName,
                ProductName = r.OrderItem.Product.Name,
                r.Reason,
                r.QuantityReturn,
                r.Status,
                r.Resolution,
                r.RefundAmount,
                r.ApprovedBy,
                ApprovedByName = r.ApprovedByStaff != null ? r.ApprovedByStaff.FullName : null,
                r.CreatedAt,
                r.ResolvedAt
            })
            .ToListAsync();

        return Ok(new { success = true, data = returns });
    }

    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetByCustomer(int customerId)
    {
        var returns = await _db.Returns
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.ReturnId,
                r.OrderId,
                r.OrderItemId,
                ProductName = r.OrderItem.Product.Name,
                r.Reason,
                r.QuantityReturn,
                r.Status,
                r.Resolution,
                r.RefundAmount,
                r.CreatedAt,
                r.ResolvedAt
            })
            .ToListAsync();

        return Ok(new { success = true, data = returns });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReturnDto dto)
    {
        var orderItem = await _db.OrderItems
            .Include(oi => oi.Order)
            .FirstOrDefaultAsync(oi => oi.OrderItemId == dto.OrderItemId);

        if (orderItem == null)
            return NotFound(new { success = false, message = "Không tìm thấy sản phẩm trong đơn hàng" });

        if (orderItem.Order.Status != "COMPLETED")
            return BadRequest(new { success = false, message = "Chỉ được trả hàng đơn đã hoàn thành" });

        if (dto.QuantityReturn <= 0 || dto.QuantityReturn > orderItem.Quantity)
            return BadRequest(new { success = false, message = "Số lượng trả không hợp lệ" });

        var ret = new Return
        {
            OrderId = orderItem.OrderId,
            OrderItemId = dto.OrderItemId,
            CustomerId = dto.CustomerId,
            Reason = dto.Reason,
            QuantityReturn = dto.QuantityReturn,
            Status = "PENDING",
            CreatedAt = DateTime.UtcNow
        };

        _db.Returns.Add(ret);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, data = ret, message = "Yêu cầu trả hàng đã được gửi" });
    }

    [HttpPatch("{id}/approve")]
    public async Task<IActionResult> Approve(int id, [FromBody] ApproveReturnDto dto)
    {
        var ret = await _db.Returns
            .Include(r => r.OrderItem)
            .FirstOrDefaultAsync(r => r.ReturnId == id);

        if (ret == null)
            return NotFound(new { success = false, message = "Không tìm thấy yêu cầu trả hàng" });

        if (ret.Status != "PENDING")
            return BadRequest(new { success = false, message = "Yêu cầu này đã được xử lý" });

        ret.Status = dto.Approved ? "APPROVED" : "REJECTED";
        ret.Resolution = dto.Resolution;
        ret.ApprovedBy = dto.StaffId;
        ret.ResolvedAt = DateTime.UtcNow;

        if (dto.Approved)
        {
            ret.RefundAmount = ret.OrderItem.UnitPrice * ret.QuantityReturn;
        }

        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = dto.Approved ? "Đã duyệt trả hàng" : "Đã từ chối trả hàng" });
    }
}

public class CreateReturnDto
{
    public int OrderItemId { get; set; }
    public int CustomerId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal QuantityReturn { get; set; }
}

public class ApproveReturnDto
{
    public bool Approved { get; set; }
    public string? Resolution { get; set; }
    public int StaffId { get; set; }
}
