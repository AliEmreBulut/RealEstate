using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.NotificationDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers;

[Authorize]
[Route("Notification")]
public sealed class NotificationController : Controller
{
    private readonly IApiService _apiService;

    public NotificationController(IApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] int pageSize = 15)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 15;

        var result = await _apiService.GetAsync<NotificationPagedResultDto>($"Notifications?page={page}&pageSize={pageSize}");
        var model = result ?? new NotificationPagedResultDto { Page = page, PageSize = pageSize };

        return View(model);
    }

    [HttpGet("latest")]
    public async Task<IActionResult> Latest()
    {
        var result = await _apiService.GetAsync<NotificationPagedResultDto>("Notifications?page=1&pageSize=5");
        if (result == null)
            return Ok(new { items = Array.Empty<ResultNotificationDto>(), unreadCount = 0 });

        return Ok(new
        {
            items = result.Items,
            unreadCount = result.UnreadCount
        });
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount()
    {
        var result = await _apiService.GetAsync<UnreadNotificationCountDto>("Notifications/unread-count");
        return Ok(new { unreadCount = result?.UnreadCount ?? 0 });
    }

    [HttpPost("read/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(long id)
    {
        if (id <= 0)
            return BadRequest(new { success = false, message = "Geçersiz bildirim ID değeri." });

        var success = await _apiService.PostAsync($"Notifications/{id}/read", new { });
        return Ok(new { success });
    }

    [HttpPost("read-all")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var success = await _apiService.PostAsync("Notifications/read-all", new { });
        return Ok(new { success });
    }
}
