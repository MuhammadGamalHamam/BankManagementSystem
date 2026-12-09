using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class NotificationsMenu : SectionMenuBase
{
    private readonly INotificationService _notificationService;
    private readonly INotificationPreferenceService _notificationPreferenceService;
    private readonly ISmartAlertService _smartAlertService;

    public NotificationsMenu(IAuditService auditService,
        INotificationService notificationService,
        INotificationPreferenceService notificationPreferenceService,
        ISmartAlertService smartAlertService) : base(auditService)
    {
        _notificationService = notificationService;
        _notificationPreferenceService = notificationPreferenceService;
        _smartAlertService = smartAlertService;
    }

    internal Menu BuildNotificationsMenu()
    {
        return new Menu("Reminders & Notifications", "Main > Reminders & Notifications", new List<MenuItem>
        {
            new("List notifications (paged)", () => ShowListAsync("Notifications", () => _notificationService.ListAsync(), n => $"{n.Title} - read: {n.IsRead} - {n.CreatedAt:yyyy-MM-dd HH:mm}")),
            new("List unread notifications", ListUnreadNotificationsAsync),
            new("View notification details", () => ViewEntityAsync("View Notification", () => _notificationService.ListAsync(), n => $"{n.Title} - read: {n.IsRead} - {n.CreatedAt:yyyy-MM-dd HH:mm}", "notification", n => { System.Console.WriteLine($"Title: {n.Title}"); System.Console.WriteLine($"Message: {n.Message}"); System.Console.WriteLine($"Read: {n.IsRead}"); System.Console.WriteLine($"Created at: {n.CreatedAt:yyyy-MM-dd HH:mm}"); })),
            new("Mark notification as read", MarkNotificationReadAsync),
            new("Mark all notifications as read", MarkAllNotificationsReadAsync),
            new("Delete notification", () => DeleteEntityAsync("Delete Notification", () => _notificationService.ListAsync(), n => $"{n.Title} - read: {n.IsRead} - {n.CreatedAt:yyyy-MM-dd HH:mm}", "notification", id => _notificationService.DeleteAsync(id), "Notification")),
            new("Restore notification", () => RestoreEntityAsync("Restore Notification", id => _notificationService.RestoreAsync(id), "Notification")),
            new("Notification preferences", () => RunSubmenuAsync(BuildNotificationPreferencesMenu())),
            new("Smart alerts", () => RunSubmenuAsync(BuildSmartAlertsMenu()))
        });
    }

    internal Menu BuildNotificationPreferencesMenu()
    {
        return new Menu("Notification Preferences", "Main > Reminders & Notifications > Notification Preferences", new List<MenuItem>
        {
            new("List notification preferences (paged)", () => ShowListAsync("Notification Preferences", () => _notificationPreferenceService.ListAsync(), p => $"{p.EventType} - SMS: {p.ChannelSms} - Email: {p.ChannelEmail} - Push: {p.ChannelPush} - enabled: {p.IsEnabled}")),
            new("View notification preference details", () => ViewEntityAsync("View Notification Preference", () => _notificationPreferenceService.ListAsync(), p => $"{p.EventType} - SMS: {p.ChannelSms} - Email: {p.ChannelEmail} - Push: {p.ChannelPush} - enabled: {p.IsEnabled}", "notification preference", p => { System.Console.WriteLine($"Event type: {p.EventType}"); System.Console.WriteLine($"SMS channel: {p.ChannelSms}"); System.Console.WriteLine($"Email channel: {p.ChannelEmail}"); System.Console.WriteLine($"Push channel: {p.ChannelPush}"); System.Console.WriteLine($"Enabled: {p.IsEnabled}"); System.Console.WriteLine($"Created at: {p.CreatedAt:yyyy-MM-dd HH:mm}"); })),
            new("Set notification preference", SetNotificationPreferenceAsync),
            new("Delete notification preference", () => DeleteEntityAsync("Delete Notification Preference", () => _notificationPreferenceService.ListAsync(), p => $"{p.EventType} - SMS: {p.ChannelSms} - Email: {p.ChannelEmail} - Push: {p.ChannelPush} - enabled: {p.IsEnabled}", "notification preference", id => _notificationPreferenceService.DeleteAsync(id), "NotificationPreference")),
            new("Restore notification preference", () => RestoreEntityAsync("Restore Notification Preference", id => _notificationPreferenceService.RestoreAsync(id), "NotificationPreference"))
        });
    }

    internal Menu BuildSmartAlertsMenu()
    {
        return new Menu("Smart Alerts", "Main > Reminders & Notifications > Smart Alerts", new List<MenuItem>
        {
            new("List smart alerts (paged)", () => ShowListAsync("Smart Alerts", () => _smartAlertService.ListAsync(), a => $"{a.AlertType} - {a.Message} - read: {a.IsRead} - {a.CreatedAt:yyyy-MM-dd}")),
            new("View smart alert details", () => ViewEntityAsync("View Smart Alert", () => _smartAlertService.ListAsync(), a => $"{a.AlertType} - {a.Message} - read: {a.IsRead} - {a.CreatedAt:yyyy-MM-dd}", "smart alert", a => { System.Console.WriteLine($"Type: {a.AlertType}"); System.Console.WriteLine($"Message: {a.Message}"); System.Console.WriteLine($"Trigger value: {a.TriggerValue:0.00}"); System.Console.WriteLine($"Read: {a.IsRead}"); System.Console.WriteLine($"Created at: {a.CreatedAt:yyyy-MM-dd HH:mm}"); })),
            new("Generate due alerts", GenerateDueAlertsAsync),
            new("Mark smart alert as read", MarkSmartAlertReadAsync),
            new("Delete smart alert", () => DeleteEntityAsync("Delete Smart Alert", () => _smartAlertService.ListAsync(), a => $"{a.AlertType} - {a.Message} - read: {a.IsRead} - {a.CreatedAt:yyyy-MM-dd}", "smart alert", id => _smartAlertService.DeleteAsync(id), "SmartAlert")),
            new("Restore smart alert", () => RestoreEntityAsync("Restore Smart Alert", id => _smartAlertService.RestoreAsync(id), "SmartAlert"))
        });
    }

    private async Task<bool> SetNotificationPreferenceAsync()
    {
        ConsoleHelper.PrintHeader("Set Notification Preference");
        Guid? userId = ReadId("User id");
        if (userId is null)
        {
            return true;
        }

        string eventType = MenuHelper.ReadRequiredText("Event type (Login, Transfer, Payment, Loan, Offer)");
        bool channelSms = MenuHelper.Confirm("Enable SMS channel?");
        bool channelEmail = MenuHelper.Confirm("Enable email channel?");
        bool channelPush = MenuHelper.Confirm("Enable push channel?");
        bool isEnabled = MenuHelper.Confirm("Enable this preference?");
        Result<NotificationPreference> result = await _notificationPreferenceService.SetPreferenceAsync(userId.Value, eventType, channelSms, channelEmail, channelPush, isEnabled);
        PrintResult(result, "Notification preference saved.", p => $"Event type: {p.EventType} - SMS: {p.ChannelSms} - Email: {p.ChannelEmail} - Push: {p.ChannelPush} - Enabled: {p.IsEnabled}");
        return true;
    }

    private async Task<bool> GenerateDueAlertsAsync()
    {
        ConsoleHelper.PrintHeader("Generate Due Alerts");
        IReadOnlyList<SmartAlert> existingAlerts = await _smartAlertService.ListAsync();
        System.Collections.Generic.HashSet<Guid> existingIds = new();
        foreach (SmartAlert existingAlert in existingAlerts)
        {
            existingIds.Add(existingAlert.Id);
        }

        int created = await _smartAlertService.GenerateDueAlertsAsync();
        ConsoleHelper.PrintSuccess($"{created} smart alerts generated.");
        if (created > 0)
        {
            IReadOnlyList<SmartAlert> alertsAfter = await _smartAlertService.ListAsync();
            System.Collections.Generic.Dictionary<SmartAlertType, int> countsByType = new();
            foreach (SmartAlert alert in alertsAfter)
            {
                if (existingIds.Contains(alert.Id))
                {
                    continue;
                }

                countsByType[alert.AlertType] = countsByType.TryGetValue(alert.AlertType, out int count) ? count + 1 : 1;
            }

            System.Collections.Generic.List<SmartAlertType> orderedTypes = new(countsByType.Keys);
            orderedTypes.Sort();
            System.Collections.Generic.List<string> typeParts = new();
            foreach (SmartAlertType alertType in orderedTypes)
            {
                typeParts.Add($"{alertType} ({countsByType[alertType]})");
            }

            if (typeParts.Count > 0)
            {
                ConsoleHelper.PrintDetails($"Generated types: {string.Join(", ", typeParts)}.");
            }
        }

        return true;
    }

    private async Task<bool> MarkSmartAlertReadAsync()
    {
        ConsoleHelper.PrintHeader("Mark Smart Alert as Read");
        IReadOnlyList<SmartAlert> alerts = await _smartAlertService.ListAsync();
        SmartAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.AlertType} - {a.Message} - read: {a.IsRead} - {a.CreatedAt:yyyy-MM-dd}", "smart alert");
        if (selected is null)
        {
            return true;
        }

        Result result = await _smartAlertService.MarkReadAsync(selected.Id);
        PrintResult(result, "Smart alert marked as read.", $"Type: {selected.AlertType} - Message: {selected.Message} - Created at: {selected.CreatedAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> ListUnreadNotificationsAsync()
    {
        ConsoleHelper.PrintHeader("Unread Notifications");
        IReadOnlyList<Notification> notifications = await _notificationService.ListUnreadAsync();
        MenuHelper.BrowsePaged(notifications, n => $"{n.Title} - {n.CreatedAt:yyyy-MM-dd HH:mm}", "Unread notifications");
        return true;
    }

    private async Task<bool> MarkNotificationReadAsync()
    {
        ConsoleHelper.PrintHeader("Mark Notification as Read");
        IReadOnlyList<Notification> notifications = await _notificationService.ListAsync();
        Notification? selected = MenuHelper.PickPaged(notifications, n => $"{n.Title} - read: {n.IsRead} - {n.CreatedAt:yyyy-MM-dd HH:mm}", "notification");
        if (selected is null)
        {
            return true;
        }

        Result result = await _notificationService.MarkAsReadAsync(selected.Id);
        PrintResult(result, "Notification marked as read.", $"Title: {selected.Title} - Message: {selected.Message} - Created at: {selected.CreatedAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> MarkAllNotificationsReadAsync()
    {
        ConsoleHelper.PrintHeader("Mark All Notifications as Read");
        int markedCount = await _notificationService.MarkAllReadAsync();
        ConsoleHelper.PrintSuccess($"{markedCount} notifications marked as read.");
        return true;
    }
}
