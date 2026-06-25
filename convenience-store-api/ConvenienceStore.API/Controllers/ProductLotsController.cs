using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductLotsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductLotsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? storeId)
    {
        var query = _db.ProductLots.AsQueryable();
        if (storeId.HasValue) query = query.Where(l => l.StoreId == storeId.Value);

        var lots = await query
            .OrderByDescending(l => l.ImportDate)
            .Select(l => new
            {
                l.LotId,
                l.LotNumber,
                l.ProductId,
                ProductName = l.Product.Name,
                l.StoreId,
                StoreName = l.Store.Name,
                l.MfgDate,
                l.ExpDate,
                l.Quantity,
                l.RemainingQty,
                l.ImportDate,
                DaysUntilExpiry = (l.ExpDate - DateTime.Today).Days,
                IsExpiringSoon = (l.ExpDate - DateTime.Today).Days <= 7 && (l.ExpDate - DateTime.Today).Days >= 0,
                IsExpired = l.ExpDate < DateTime.Today
            })
            .ToListAsync();

        return Ok(new { success = true, data = lots });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductLotDto dto)
    {
        var lot = new ConvenienceStore.Domain.Entities.ProductLot
        {
            ProductId = dto.ProductId,
            StoreId = dto.StoreId,
            LotNumber = dto.LotNumber,
            MfgDate = dto.MfgDate,
            ExpDate = dto.ExpDate,
            Quantity = dto.Quantity,
            RemainingQty = dto.Quantity,
            ImportDate = DateTime.Today
        };

        _db.ProductLots.Add(lot);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, data = lot, message = "Thêm lô hàng thành công" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var lot = await _db.ProductLots.FindAsync(id);
        if (lot == null) return NotFound(new { success = false, message = "Không tìm thấy lô hàng" });

        _db.ProductLots.Remove(lot);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Xóa lô hàng thành công" });
    }
}

public class CreateProductLotDto
{
    public int ProductId { get; set; }
    public int StoreId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public DateTime? MfgDate { get; set; }
    public DateTime ExpDate { get; set; }
    public decimal Quantity { get; set; }
}
