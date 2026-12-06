using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class NotificationPreferenceService : INotificationPreferenceService
{
    private readonly IRepository<NotificationPreference> _preferences;
    private readonly IRepository<AppUser> _users;

    public NotificationPreferenceService(IRepository<NotificationPreference> preferences, IRepository<AppUser> users)
    {
        _preferences = preferences;
        _users = users;
    }

    public async Task<IReadOnlyList<NotificationPreference>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<NotificationPreference> preferences = await _preferences.GetAllAsync(cancellationToken);
        return preferences.OrderByDescending(p => p.CreatedAt).ToList();
    }

    public async Task<Result<NotificationPreference>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        NotificationPreference? preference = await _preferences.GetByIdAsync(id, cancellationToken);
        if (preference is null)
        {
            return Result<NotificationPreference>.Failure("Notification preference not found.");
        }

        return Result<NotificationPreference>.Success(preference);
    }

    public async Task<IReadOnlyList<NotificationPreference>> GetForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<NotificationPreference> preferences = await _preferences.FindAsync(p => p.AppUserId == userId, cancellationToken);
        return preferences.OrderBy(p => p.EventType).ToList();
    }

    public async Task<Result<NotificationPreference>> CreateAsync(NotificationPreference preference, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(preference.EventType))
        {
            return Result<NotificationPreference>.Failure("Event type is required.");
        }

        AppUser? user = await _users.GetByIdAsync(preference.AppUserId, cancellationToken);
        if (user is null)
        {
            return Result<NotificationPreference>.Failure("User not found.");
        }

        IReadOnlyList<NotificationPreference> duplicates = await _preferences.FindAsync(
            p => p.AppUserId == preference.AppUserId && p.EventType.Equals(preference.EventType, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<NotificationPreference>.Failure("A preference already exists for this user and event type.");
        }

        await _preferences.AddAsync(preference, cancellationToken);
        return Result<NotificationPreference>.Success(preference);
    }

    public async Task<Result<NotificationPreference>> SetPreferenceAsync(Guid userId, string eventType, bool channelSms, bool channelEmail, bool channelPush, bool isEnabled, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(eventType))
        {
            return Result<NotificationPreference>.Failure("Event type is required.");
        }

        AppUser? user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result<NotificationPreference>.Failure("User not found.");
        }

        IReadOnlyList<NotificationPreference> existing = await _preferences.FindAsync(
            p => p.AppUserId == userId && p.EventType.Equals(eventType, StringComparison.OrdinalIgnoreCase), cancellationToken);
        NotificationPreference? preference = existing.FirstOrDefault();
        if (preference is not null)
        {
            preference.ChannelSms = channelSms;
            preference.ChannelEmail = channelEmail;
            preference.ChannelPush = channelPush;
            preference.IsEnabled = isEnabled;
            await _preferences.UpdateAsync(preference, cancellationToken);
            return Result<NotificationPreference>.Success(preference);
        }

        NotificationPreference created = new()
        {
            AppUserId = userId,
            EventType = eventType,
            ChannelSms = channelSms,
            ChannelEmail = channelEmail,
            ChannelPush = channelPush,
            IsEnabled = isEnabled
        };
        await _preferences.AddAsync(created, cancellationToken);
        return Result<NotificationPreference>.Success(created);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        NotificationPreference? preference = await _preferences.GetByIdAsync(id, cancellationToken);
        if (preference is null)
        {
            return Result.Failure("Notification preference not found.");
        }

        await _preferences.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _preferences.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
