using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public UploadController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("image")]
    [Authorize]
    [RequestSizeLimit(5 * 1024 * 1024)] // Max 5MB
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { success = false, message = "Vui long chon file anh" });

        // Validate file type
        var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType.ToLower()))
            return BadRequest(new { success = false, message = "Chi chap nhan file JPG, PNG, GIF, WEBP" });

        // Create uploads directory
        var uploadsDir = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "products");
        if (!Directory.Exists(uploadsDir))
            Directory.CreateDirectory(uploadsDir);

        // Generate unique filename
        var ext = Path.GetExtension(file.FileName).ToLower();
        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsDir, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var url = $"/uploads/products/{fileName}";

        return Ok(new
        {
            success = true,
            message = "Upload thanh cong",
            data = new { url, fileName }
        });
    }

    [HttpDelete("image/{fileName}")]
    [Authorize]
    public IActionResult DeleteImage(string fileName)
    {
        var filePath = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "products", fileName);

        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
            return Ok(new { success = true, message = "Da xoa anh" });
        }

        return NotFound(new { success = false, message = "Khong tim thay file" });
    }
}
