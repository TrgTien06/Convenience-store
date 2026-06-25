using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Lay tat ca danh muc
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _db.Categories
            .Select(c => new
            {
                c.CategoryId,
                c.Name,
                c.ParentId,
                IsPerishable = c.IsPerishable.ToString(),
                AllowReturn = c.AllowReturn.ToString(),
                ProductCount = _db.Products.Count(p => p.CategoryId == c.CategoryId && p.IsActive == 'Y')
            })
            .OrderBy(c => c.Name)
            .ToListAsync();

        return Ok(new { success = true, data = categories });
    }

    /// <summary>
    /// Lay danh muc theo ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return NotFound(new { success = false, message = "Danh muc khong ton tai" });

        return Ok(new { success = true, data = category });
    }

    /// <summary>
    /// Tao danh muc moi
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var category = new ConvenienceStore.Domain.Entities.Category
        {
            Name = dto.Name,
            ParentId = dto.ParentId,
            IsPerishable = dto.IsPerishable ? 'Y' : 'N',
            AllowReturn = dto.AllowReturn ? 'Y' : 'N'
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = category.CategoryId },
            new { success = true, data = category });
    }

    /// <summary>
    /// Cap nhat danh muc
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateCategoryDto dto)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return NotFound(new { success = false, message = "Danh muc khong ton tai" });

        category.Name = dto.Name;
        category.ParentId = dto.ParentId;
        category.IsPerishable = dto.IsPerishable ? 'Y' : 'N';
        category.AllowReturn = dto.AllowReturn ? 'Y' : 'N';

        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = category });
    }

    /// <summary>
    /// Xoa danh muc
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return NotFound(new { success = false, message = "Danh muc khong ton tai" });

        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            return BadRequest(new { success = false, message = "Khong the xoa danh muc co san pham" });

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, message = "Xoa thanh cong" });
    }
}

public class CreateCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public bool IsPerishable { get; set; }
    public bool AllowReturn { get; set; } = true;
}
