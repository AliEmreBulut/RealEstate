using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.NotificationDtos;
using RealEstate_Dapper_Api.Repositories.NotificationRepository;

namespace RealEstate_Dapper_Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class NotificationsController : ControllerBase
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationsController(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var result = await _notificationRepository.GetUserNotificationsAsync(userId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var count = await _notificationRepository.GetUnreadCountAsync(userId);
        return Ok(new UnreadNotificationCountDto { UnreadCount = count });
    }

    [HttpPost("{id}/read")]
    public async Task<IActionResult> MarkAsRead(long id)
    {
        if (id <= 0)
            return BadRequest("Geçersiz bildirim numarası.");

        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var marked = await _notificationRepository.MarkAsReadAsync(id, userId);
        if (!marked)
            return NotFound("Bildirim bulunamadı.");

        return Ok(new { success = true, message = "Bildirim okundu olarak işaretlendi." });
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var affected = await _notificationRepository.MarkAllAsReadAsync(userId);
        return Ok(new { success = true, affectedCount = affected, message = "Tüm bildirimler okundu olarak işaretlendi." });
    }

    private bool TryGetCurrentUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }
}
