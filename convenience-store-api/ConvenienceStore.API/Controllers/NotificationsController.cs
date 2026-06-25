using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Application.Interfaces;

namespace ConvenienceStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet("{userType}/{userId}")]
    public async Task<IActionResult> GetByUser(string userType, int userId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _notificationService.GetByUserAsync(userType.ToUpper(), userId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{userType}/{userId}/count")]
    public async Task<IActionResult> GetCount(string userType, int userId)
    {
        var result = await _notificationService.GetCountAsync(userType.ToUpper(), userId);
        return Ok(result);
    }

    [HttpPut("{notificationId}/read")]
    public async Task<IActionResult> MarkAsRead(int notificationId, [FromQuery] int userId)
    {
        var result = await _notificationService.MarkAsReadAsync(notificationId, userId);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpPut("{userType}/{userId}/read-all")]
    public async Task<IActionResult> MarkAllAsRead(string userType, int userId)
    {
        var result = await _notificationService.MarkAllAsReadAsync(userType.ToUpper(), userId);
        return Ok(result);
    }
}
