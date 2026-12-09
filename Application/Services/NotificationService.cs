using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class NotificationService : INotificationService
{
    private readonly IRepository<Notification> _notifications;

    public NotificationService(IRepository<Notification> notifications)
    {
        _notifications = notifications;
    }

    public async Task<IReadOnlyList<Notification>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Notification> notifications = await _notifications.GetAllAsync(cancellationToken);
        return notifications.OrderByDescending(n => n.CreatedAt).ToList();
    }

    public async Task<IReadOnlyList<Notification>> ListUnreadAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Notification> notifications = await _notifications.FindAsync(n => !n.IsRead, cancellationToken);
        return notifications.OrderByDescending(n => n.CreatedAt).ToList();
    }

    public async Task<int> CountUnreadAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Notification> notifications = await _notifications.FindAsync(n => !n.IsRead, cancellationToken);
        return notifications.Count;
    }

    public async Task<Notification> NotifyAsync(Guid? userId, string title, string message, CancellationToken cancellationToken = default)
    {
        Notification notification = new()
        {
            UserId = userId,
            Title = title,
            Message = message,
            IsRead = false,
            Channel = NotificationChannel.InApp
        };
        await _notifications.AddAsync(notification, cancellationToken);
        return notification;
    }

    public async Task<Notification> NotifyAsync(Guid? userId, string title, string message, NotificationChannel channel, CancellationToken cancellationToken = default)
    {
        Notification notification = new()
        {
            UserId = userId,
            Title = title,
            Message = message,
            IsRead = false,
            Channel = channel
        };
        await _notifications.AddAsync(notification, cancellationToken);
        if (channel != NotificationChannel.InApp)
        {
            System.Console.WriteLine($"[Notification log] Channel: {channel}, User: {(userId?.ToString() ?? "all")}, Title: {title}");
        }

        return notification;
    }

    public async Task<Result> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Notification? notification = await _notifications.GetByIdAsync(id, cancellationToken);
        if (notification is null)
        {
            return Result.Failure("Notification not found.");
        }

        notification.IsRead = true;
        await _notifications.UpdateAsync(notification, cancellationToken);
        return Result.Success();
    }

    public async Task<int> MarkAllReadAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Notification> unread = await _notifications.FindAsync(n => !n.IsRead, cancellationToken);
        foreach (Notification notification in unread)
        {
            notification.IsRead = true;
            await _notifications.UpdateAsync(notification, cancellationToken);
        }

        return unread.Count;
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Notification? notification = await _notifications.GetByIdAsync(id, cancellationToken);
        if (notification is null)
        {
            return Result.Failure("Notification not found.");
        }

        await _notifications.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _notifications.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
