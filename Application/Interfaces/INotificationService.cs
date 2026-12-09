using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface INotificationService
{
    Task<IReadOnlyList<Notification>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Notification>> ListUnreadAsync(CancellationToken cancellationToken = default);
    Task<int> CountUnreadAsync(CancellationToken cancellationToken = default);
    Task<Notification> NotifyAsync(Guid? userId, string title, string message, CancellationToken cancellationToken = default);
    Task<Notification> NotifyAsync(Guid? userId, string title, string message, NotificationChannel channel, CancellationToken cancellationToken = default);
    Task<Result> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> MarkAllReadAsync(CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
