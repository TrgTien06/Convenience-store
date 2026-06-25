using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Application.Interfaces;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // ===== VIEWS =====

    [HttpGet("products/overview")]
    public async Task<IActionResult> GetProductOverview()
    {
        var result = await _dashboardService.GetProductOverviewAsync();
        return Ok(result);
    }

    [HttpGet("customers/stats")]
    public async Task<IActionResult> GetCustomerStats()
    {
        var result = await _dashboardService.GetCustomerStatsAsync();
        return Ok(result);
    }

    [HttpGet("stores/revenue")]
    public async Task<IActionResult> GetStoreRevenueRanking()
    {
        var result = await _dashboardService.GetStoreRevenueRankingAsync();
        return Ok(result);
    }

    [HttpGet("products/expiring")]
    public async Task<IActionResult> GetExpiringProducts([FromQuery] int? storeId)
    {
        var result = await _dashboardService.GetExpiringProductsAsync(storeId);
        return Ok(result);
    }

    // ===== FUNCTIONS =====

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue([FromQuery] int storeId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var result = await _dashboardService.GetRevenueAsync(storeId, fromDate, toDate);
        return Ok(result);
    }

    [HttpGet("loyalty-points")]
    public async Task<IActionResult> CalculateLoyaltyPoints([FromQuery] decimal totalAmount)
    {
        var result = await _dashboardService.CalculateLoyaltyPointsAsync(totalAmount);
        return Ok(result);
    }

    [HttpGet("check-stock")]
    public async Task<IActionResult> CheckStock([FromQuery] int productId, [FromQuery] int storeId, [FromQuery] decimal quantity)
    {
        var result = await _dashboardService.CheckStockAsync(productId, storeId, quantity);
        return Ok(result);
    }

    [HttpGet("generate-order-code")]
    public async Task<IActionResult> GenerateOrderCode([FromQuery] int storeId)
    {
        var result = await _dashboardService.GenerateOrderCodeAsync(storeId);
        return Ok(result);
    }

    // ===== PROCEDURES =====

    [HttpPost("orders/{orderId}/place")]
    public async Task<IActionResult> PlaceOrder(int orderId)
    {
        var result = await _dashboardService.PlaceOrderAsync(orderId);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("flash-sales/auto-expiry")]
    public async Task<IActionResult> AutoFlashSaleExpiry([FromQuery] int daysBefore = 3, [FromQuery] int discountPct = 30)
    {
        var result = await _dashboardService.AutoFlashSaleExpiryAsync(daysBefore, discountPct);
        return Ok(result);
    }

    [HttpPost("returns/{returnId}/process")]
    public async Task<IActionResult> ProcessReturn(int returnId, [FromQuery] int staffId, [FromQuery] string resolution)
    {
        var result = await _dashboardService.ProcessReturnAsync(returnId, staffId, resolution);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    // ===== PACKAGE =====

    [HttpGet("stores/{storeId}/summary")]
    public async Task<IActionResult> GetStoreSummary(int storeId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var result = await _dashboardService.GetStoreSummaryAsync(storeId, fromDate, toDate);
        return Ok(result);
    }

    [HttpGet("stores/{storeId}/top-products")]
    public async Task<IActionResult> GetTopProducts(int storeId, [FromQuery] int topN = 5)
    {
        var result = await _dashboardService.GetTopProductsAsync(storeId, topN);
        return Ok(result);
    }

    [HttpPost("customers/update-tiers")]
    public async Task<IActionResult> UpdateCustomerTiers()
    {
        var result = await _dashboardService.UpdateCustomerTiersAsync();
        return Ok(result);
    }
}
