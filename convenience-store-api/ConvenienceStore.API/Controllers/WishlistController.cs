using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Application.Interfaces;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    [HttpGet("{customerId}")]
    public async Task<IActionResult> GetByCustomer(int customerId, [FromQuery] int? storeId)
    {
        var result = await _wishlistService.GetByCustomerAsync(customerId, storeId);
        return Ok(result);
    }

    [HttpPost("{customerId}/add/{productId}")]
    public async Task<IActionResult> Add(int customerId, int productId)
    {
        var result = await _wishlistService.AddAsync(customerId, productId);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{customerId}/remove/{productId}")]
    public async Task<IActionResult> Remove(int customerId, int productId)
    {
        var result = await _wishlistService.RemoveAsync(customerId, productId);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{customerId}/check/{productId}")]
    public async Task<IActionResult> Check(int customerId, int productId)
    {
        var result = await _wishlistService.IsInWishlistAsync(customerId, productId);
        return Ok(result);
    }
}
