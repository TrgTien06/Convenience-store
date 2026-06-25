using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Application.DTOs.Orders;
using ConvenienceStore.Application.Interfaces;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private int GetUserId()
        => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>
    /// Lay tat ca don hang (Admin/Manager)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "ADMIN,MANAGER,CASHIER,PICKER")]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var result = await _orderService.GetAllAsync(status, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Tao don hang moi
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var customerId = GetUserId();
        var result = await _orderService.CreateAsync(customerId, dto);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetById),
            new { id = result.Data!.OrderId }, result);
    }

    /// <summary>
    /// Lay chi tiet don hang (Admin/Staff)
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _orderService.GetByIdAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Lay danh sach don hang cua khach hang dang dang nhap
    /// </summary>
    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var customerId = GetUserId();
        var result = await _orderService.GetByCustomerAsync(customerId, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Lay chi tiet don hang (Customer - co kiem tra quyen)
    /// </summary>
    [HttpGet("detail/{orderId:int}")]
    public async Task<IActionResult> GetOrderDetail(int orderId)
    {
        var userId = GetUserId();
        var result = await _orderService.GetOrderDetailAsync(orderId, userId);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Lay don hang theo cua hang (Staff)
    /// </summary>
    [HttpGet("store/{storeId:int}")]
    [Authorize(Roles = "ADMIN,MANAGER,CASHIER,PICKER")]
    public async Task<IActionResult> GetByStore(
        int storeId,
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _orderService.GetByStoreAsync(
            storeId, status, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Cap nhat trang thai don hang (Staff)
    /// </summary>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "ADMIN,MANAGER,CASHIER,PICKER")]
    public async Task<IActionResult> UpdateStatus(
        int id, [FromBody] UpdateStatusRequest request)
    {
        var result = await _orderService.UpdateStatusAsync(id, request.Status);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    /// <summary>
    /// Huy don hang (Customer)
    /// </summary>
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var customerId = GetUserId();
        var result = await _orderService.CancelAsync(id, customerId);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }
}

public class UpdateStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
