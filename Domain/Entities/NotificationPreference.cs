using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class NotificationPreference : BaseEntity
{
    public Guid AppUserId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public bool ChannelSms { get; set; }
    public bool ChannelEmail { get; set; }
    public bool ChannelPush { get; set; }
    public bool IsEnabled { get; set; }
}
