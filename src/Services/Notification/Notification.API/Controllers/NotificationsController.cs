using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notification.API.Services;
using System.Security.Claims;

namespace Notification.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationRepository _repo;

    public NotificationsController(NotificationRepository repo)
    {
        _repo = repo;
    }

    private Guid GetTenantId() =>
        Guid.TryParse(User.FindFirst("TenantId")?.Value, out var id) ? id : Guid.Empty;

    // GET: api/Notifications
    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var notifications = await _repo.GetAllAsync(GetTenantId());
        return Ok(new { totalCount = notifications.Count, notifications });
    }

    // GET: api/Notifications/unread
    [HttpGet("unread")]
    public async Task<ActionResult> GetUnread()
    {
        var notifications = await _repo.GetUnreadAsync(GetTenantId());
        return Ok(new { totalCount = notifications.Count, notifications });
    }

    // GET: api/Notifications/count
    [HttpGet("count")]
    public async Task<ActionResult> GetUnreadCount()
    {
        var count = await _repo.GetUnreadCountAsync(GetTenantId());
        return Ok(new { unreadCount = count });
    }

    // PUT: api/Notifications/{id}/read
    [HttpPut("{id}/read")]
    public async Task<ActionResult> MarkAsRead(string id)
    {
        await _repo.MarkAsReadAsync(id);
        return Ok(new { message = "Notification marked as read" });
    }

    // GET: api/Notifications/health
    [AllowAnonymous]
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            service = "Notification API",
            timestamp = DateTime.UtcNow,
            subscribedEvents = new[]
            {
                "equipment.created",
                "workorder.created",
                "workorder.assigned",
                "workorder.completed"
            }
        });
    }
}