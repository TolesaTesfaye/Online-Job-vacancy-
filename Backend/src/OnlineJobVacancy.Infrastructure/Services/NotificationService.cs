using Microsoft.EntityFrameworkCore;
using OnlineJobVacancy.Application.DTOs;
using OnlineJobVacancy.Application.Interfaces;
using OnlineJobVacancy.Domain.Entities;
using OnlineJobVacancy.Domain.Enums;
using OnlineJobVacancy.Domain.Exceptions;
using OnlineJobVacancy.Infrastructure.Persistence;

namespace OnlineJobVacancy.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _db;

    public NotificationService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<NotificationListDto> GetForUserAsync(Guid userId, int take = 25, CancellationToken ct = default)
    {
        take = Math.Clamp(take, 1, 100);

        var unreadCount = await _db.Notifications
            .AsNoTracking()
            .CountAsync(n => n.UserId == userId && !n.IsRead, ct);

        var items = await _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                Link = n.Link,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(ct);

        return new NotificationListDto
        {
            UnreadCount = unreadCount,
            Items = items
        };
    }

    public async Task MarkAsReadAsync(Guid userId, Guid notificationId, CancellationToken ct = default)
    {
        var notif = await _db.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId, ct)
            ?? throw new NotFoundException("Notification not found.");

        if (notif.UserId != userId)
        {
            throw new ForbiddenException("You can only update your own notifications.");
        }

        if (!notif.IsRead)
        {
            notif.IsRead = true;
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task MarkAllAsReadAsync(Guid userId, CancellationToken ct = default)
    {
        var unread = await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(ct);

        if (unread.Count == 0) return;

        foreach (var n in unread)
        {
            n.IsRead = true;
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task CreateAsync(Guid userId, string title, string message, string type, string? link = null, CancellationToken ct = default)
    {
        _db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            Link = link,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task NotifyCompanyAsync(Guid companyId, string title, string message, string type, string? link = null, CancellationToken ct = default)
    {
        var userIds = await _db.Users
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId && u.IsActive && u.UserRole == UserRole.Employer)
            .Select(u => u.Id)
            .ToListAsync(ct);

        if (userIds.Count == 0) return;

        var now = DateTime.UtcNow;
        foreach (var uid in userIds)
        {
            _db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = uid,
                Title = title,
                Message = message,
                Type = type,
                Link = link,
                IsRead = false,
                CreatedAt = now
            });
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task NotifyActiveSeekersAsync(string title, string message, string type, string? link = null, CancellationToken ct = default)
    {
        var userIds = await _db.Users
            .AsNoTracking()
            .Where(u => u.IsActive && u.UserRole == UserRole.JobSeeker)
            .Select(u => u.Id)
            .Take(200)
            .ToListAsync(ct);

        if (userIds.Count == 0) return;

        var now = DateTime.UtcNow;
        foreach (var uid in userIds)
        {
            _db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = uid,
                Title = title,
                Message = message,
                Type = type,
                Link = link,
                IsRead = false,
                CreatedAt = now
            });
        }
        await _db.SaveChangesAsync(ct);
    }
}
