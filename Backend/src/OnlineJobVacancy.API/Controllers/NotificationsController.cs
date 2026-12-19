using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineJobVacancy.API.Extensions;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;

namespace OnlineJobVacancy.API.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notifications;

    public NotificationsController(INotificationService notifications)
    {
        _notifications = notifications;
    }

    /// <summary>List the authenticated user's notifications and unread count.</summary>
    [HttpGet]
    public async Task<ActionResult<NotificationListDto>> GetMine([FromQuery] int take = 25, CancellationToken ct = default)
        => Ok(await _notifications.GetForUserAsync(User.GetUserId(), take, ct));

    /// <summary>Mark a single notification as read.</summary>
    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct)
    {
        await _notifications.MarkAsReadAsync(User.GetUserId(), id, ct);
        return NoContent();
    }

    /// <summary>Mark all of the authenticated user's notifications as read.</summary>
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct)
    {
        await _notifications.MarkAllAsReadAsync(User.GetUserId(), ct);
        return NoContent();
    }
}
