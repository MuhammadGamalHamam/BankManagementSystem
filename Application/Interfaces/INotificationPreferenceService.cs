using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface INotificationPreferenceService
{
    Task<IReadOnlyList<NotificationPreference>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<NotificationPreference>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationPreference>> GetForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result<NotificationPreference>> CreateAsync(NotificationPreference preference, CancellationToken cancellationToken = default);
    Task<Result<NotificationPreference>> SetPreferenceAsync(Guid userId, string eventType, bool channelSms, bool channelEmail, bool channelPush, bool isEnabled, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
