using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Application.DTOs.FlashSales;
using ConvenienceStore.Application.Interfaces;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlashSalesController : ControllerBase
{
    private readonly IFlashSaleService _flashSaleService;

    public FlashSalesController(IFlashSaleService flashSaleService)
    {
        _flashSaleService = flashSaleService;
    }

    /// <summary>
    /// Lay tat ca Flash Sale (Admin)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "ADMIN,MANAGER")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _flashSaleService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Lay danh sach Flash Sale dang hoat dong
    /// </summary>
    [HttpGet("active")]
    public async Task<IActionResult> GetActive([FromQuery] int? storeId = null)
    {
        var result = await _flashSaleService.GetActiveAsync(storeId);
        return Ok(result);
    }

    /// <summary>
    /// Tao Flash Sale thu cong (Admin/Manager)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "ADMIN,MANAGER")]
    public async Task<IActionResult> Create([FromBody] CreateFlashSaleDto dto)
    {
        var result = await _flashSaleService.CreateManualAsync(dto);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetActive), result);
    }

    /// <summary>
    /// Bat/Tat Flash Sale (Admin/Manager)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN,MANAGER")]
    public async Task<IActionResult> Toggle(int id, [FromBody] ToggleFlashSaleRequest request)
    {
        var activate = request.IsActive == "Y";
        var result = await _flashSaleService.ToggleAsync(id, activate);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Tat Flash Sale (Admin/Manager)
    /// </summary>
    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "ADMIN,MANAGER")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await _flashSaleService.DeactivateAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Xoa Flash Sale (Admin/Manager)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN,MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _flashSaleService.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }
}

public class ToggleFlashSaleRequest
{
    public string IsActive { get; set; } = "Y";
}
