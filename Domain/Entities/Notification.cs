using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid? UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public NotificationChannel Channel { get; set; }
}
