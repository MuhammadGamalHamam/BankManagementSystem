using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class LoginAlert : BaseEntity
{
    public Guid AppUserId { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public DateTime LoginAt { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public bool WasSuccessful { get; set; }
    public LoginAlertStatus Status { get; set; }
}
