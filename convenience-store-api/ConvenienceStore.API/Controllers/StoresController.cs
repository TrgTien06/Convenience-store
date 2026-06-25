using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoresController : ControllerBase
{
    private readonly AppDbContext _db;

    public StoresController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Lay tat ca cua hang
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var stores = await _db.Stores
            .Where(s => s.IsActive == 'Y')
            .Select(s => new
            {
                s.StoreId,
                s.Name,
                s.Address,
                s.Phone,
                s.Lat,
                s.Lng,
                s.OpenTime,
                s.CloseTime,
                IsActive = s.IsActive.ToString()
            })
            .OrderBy(s => s.Name)
            .ToListAsync();

        return Ok(new { success = true, data = stores });
    }

    /// <summary>
    /// Lay cua hang theo ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var store = await _db.Stores.FindAsync(id);
        if (store == null)
            return NotFound(new { success = false, message = "Cua hang khong ton tai" });

        return Ok(new { success = true, data = store });
    }

    /// <summary>
    /// Tao cua hang moi
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStoreDto dto)
    {
        var store = new ConvenienceStore.Domain.Entities.Store
        {
            Name = dto.Name,
            Address = dto.Address,
            Phone = dto.Phone,
            Lat = dto.Lat,
            Lng = dto.Lng,
            OpenTime = dto.OpenTime,
            CloseTime = dto.CloseTime,
            IsActive = 'Y'
        };

        _db.Stores.Add(store);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = store.StoreId },
            new { success = true, data = store });
    }

    /// <summary>
    /// Cap nhat cua hang
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateStoreDto dto)
    {
        var store = await _db.Stores.FindAsync(id);
        if (store == null)
            return NotFound(new { success = false, message = "Cua hang khong ton tai" });

        store.Name = dto.Name;
        store.Address = dto.Address;
        store.Phone = dto.Phone;
        store.Lat = dto.Lat;
        store.Lng = dto.Lng;
        store.OpenTime = dto.OpenTime;
        store.CloseTime = dto.CloseTime;

        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = store });
    }

    /// <summary>
    /// Xoa cua hang (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var store = await _db.Stores.FindAsync(id);
        if (store == null)
            return NotFound(new { success = false, message = "Cua hang khong ton tai" });

        store.IsActive = 'N';
        await _db.SaveChangesAsync();
        return Ok(new { success = true, message = "Xoa thanh cong" });
    }
}

public class CreateStoreDto
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public decimal? Lat { get; set; }
    public decimal? Lng { get; set; }
    public string? OpenTime { get; set; }
    public string? CloseTime { get; set; }
}
