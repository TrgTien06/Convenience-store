using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Application.Interfaces;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> ExportRevenue(
        [FromQuery] int? storeId,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var from = fromDate ?? DateTime.UtcNow.AddMonths(-1);
        var to = toDate ?? DateTime.UtcNow;
        var bytes = await _reportService.ExportRevenueReportAsync(storeId, from, to);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"BaoCao_DoanhThu_{from:ddMMyyyy}_{to:ddMMyyyy}.xlsx");
    }

    [HttpGet("inventory")]
    public async Task<IActionResult> ExportInventory([FromQuery] int? storeId)
    {
        var bytes = await _reportService.ExportInventoryReportAsync(storeId);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"BaoCao_TonKho_{DateTime.Now:ddMMyyyy}.xlsx");
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> ExportTopProducts(
        [FromQuery] int? storeId,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int topN = 20)
    {
        var from = fromDate ?? DateTime.UtcNow.AddMonths(-1);
        var to = toDate ?? DateTime.UtcNow;
        var bytes = await _reportService.ExportTopProductsReportAsync(storeId, from, to, topN);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"BaoCao_TopSanPham_{from:ddMMyyyy}_{to:ddMMyyyy}.xlsx");
    }

    [HttpGet("orders")]
    public async Task<IActionResult> ExportOrders(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? status)
    {
        var from = fromDate ?? DateTime.UtcNow.AddMonths(-1);
        var to = toDate ?? DateTime.UtcNow;
        var bytes = await _reportService.ExportOrdersReportAsync(from, to, status);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"BaoCao_DonHang_{from:ddMMyyyy}_{to:ddMMyyyy}.xlsx");
    }
}
