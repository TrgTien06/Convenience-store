using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomerAddressesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomerAddressesController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId()
        => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>
    /// Lay danh sach dia chi cua khach hang
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMyAddresses()
    {
        var customerId = GetUserId();
        var addresses = await _db.CustomerAddresses
            .Where(a => a.CustomerId == customerId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.AddressId)
            .Select(a => new
            {
                a.AddressId,
                a.CustomerId,
                a.Label,
                a.Street,
                a.District,
                a.City,
                a.Lat,
                a.Lng,
                IsDefault = a.IsDefault.ToString()
            })
            .ToListAsync();

        return Ok(new { success = true, data = addresses });
    }

    /// <summary>
    /// Tao dia chi moi
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAddressDto dto)
    {
        var customerId = GetUserId();

        // Neu la dia chi dau tien, tu dong set default
        var hasAny = await _db.CustomerAddresses
            .AnyAsync(a => a.CustomerId == customerId);

        var address = new CustomerAddress
        {
            CustomerId = customerId,
            Label = dto.Label,
            Street = dto.Street,
            District = dto.District,
            City = dto.City,
            Lat = dto.Lat,
            Lng = dto.Lng,
            IsDefault = hasAny ? 'N' : 'Y'
        };

        _db.CustomerAddresses.Add(address);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            data = new
            {
                address.AddressId,
                address.CustomerId,
                address.Label,
                address.Street,
                address.District,
                address.City,
                address.Lat,
                address.Lng,
                IsDefault = address.IsDefault.ToString()
            },
            message = "Tao dia chi thanh cong"
        });
    }

    /// <summary>
    /// Tao dia chi nhanh (chi can street) - dung cho checkout
    /// </summary>
    [HttpPost("quick")]
    public async Task<IActionResult> QuickCreate([FromBody] QuickAddressDto dto)
    {
        var customerId = GetUserId();

        var address = new CustomerAddress
        {
            CustomerId = customerId,
            Label = "Giao hang",
            Street = dto.Street,
            District = dto.District ?? "",
            City = dto.City ?? "TP.HCM",
            IsDefault = 'N'
        };

        _db.CustomerAddresses.Add(address);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            data = new { address.AddressId },
            message = "Tao dia chi thanh cong"
        });
    }

    /// <summary>
    /// Xoa dia chi
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var customerId = GetUserId();
        var address = await _db.CustomerAddresses
            .FirstOrDefaultAsync(a => a.AddressId == id && a.CustomerId == customerId);

        if (address == null)
            return NotFound(new { success = false, message = "Dia chi khong ton tai" });

        _db.CustomerAddresses.Remove(address);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Xoa dia chi thanh cong" });
    }

    /// <summary>
    /// Set dia chi mac dinh
    /// </summary>
    [HttpPatch("{id}/set-default")]
    public async Task<IActionResult> SetDefault(int id)
    {
        var customerId = GetUserId();

        // Bo default cu
        var currentDefaults = await _db.CustomerAddresses
            .Where(a => a.CustomerId == customerId && a.IsDefault == 'Y')
            .ToListAsync();

        foreach (var addr in currentDefaults)
            addr.IsDefault = 'N';

        // Set default moi
        var address = await _db.CustomerAddresses
            .FirstOrDefaultAsync(a => a.AddressId == id && a.CustomerId == customerId);

        if (address == null)
            return NotFound(new { success = false, message = "Dia chi khong ton tai" });

        address.IsDefault = 'Y';
        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Da set dia chi mac dinh" });
    }
}

public class CreateAddressDto
{
    public string? Label { get; set; }
    public string Street { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public decimal? Lat { get; set; }
    public decimal? Lng { get; set; }
}

public class QuickAddressDto
{
    public string Street { get; set; } = string.Empty;
    public string? District { get; set; }
    public string? City { get; set; }
}
