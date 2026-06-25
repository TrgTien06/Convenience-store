using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Application.DTOs.Coupons;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly ICouponService _couponService;

    public CouponsController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _couponService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _couponService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCouponDto dto)
    {
        var result = await _couponService.CreateAsync(dto);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateCouponDto dto)
    {
        var result = await _couponService.UpdateAsync(id, dto);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _couponService.DeleteAsync(id);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("validate")]
    public async Task<IActionResult> Validate([FromBody] ValidateCouponRequest request)
    {
        var result = await _couponService.ValidateCouponAsync(
            request.Code, request.CustomerId, request.OrderTotal);
        return Ok(result);
    }

    [HttpGet("available/{customerId}")]
    public async Task<IActionResult> GetAvailable(int customerId)
    {
        var result = await _couponService.GetAvailableForCustomerAsync(customerId);
        return Ok(result);
    }
}

public class ValidateCouponRequest
{
    public string Code { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public decimal OrderTotal { get; set; }
}
