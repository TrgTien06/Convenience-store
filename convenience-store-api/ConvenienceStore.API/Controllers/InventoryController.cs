using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Application.Interfaces;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "ADMIN,MANAGER")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// Lay tat ca ton kho (Admin)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? storeId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100)
    {
        var result = await _inventoryService.GetAllAsync(storeId, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Lay ton kho theo cua hang
    /// </summary>
    [HttpGet("store/{storeId}")]
    public async Task<IActionResult> GetByStore(
        int storeId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var result = await _inventoryService.GetByStoreAsync(storeId, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Lay danh sach san pham ton kho thap
    /// </summary>
    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock([FromQuery] int? storeId = null)
    {
        var result = await _inventoryService.GetLowStockAsync(storeId);
        return Ok(result);
    }

    /// <summary>
    /// Lay danh sach lo hang sap het han
    /// </summary>
    [HttpGet("expiring-lots")]
    public async Task<IActionResult> GetExpiringLots([FromQuery] int? storeId = null)
    {
        var result = await _inventoryService.GetExpiringLotsAsync(storeId);
        return Ok(result);
    }

    /// <summary>
    /// Kiem tra ton kho 1 san pham tai 1 cua hang
    /// </summary>
    [HttpGet("check")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckStock(
        [FromQuery] int productId,
        [FromQuery] int storeId)
    {
        var result = await _inventoryService.GetProductStockAsync(productId, storeId);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }
}
