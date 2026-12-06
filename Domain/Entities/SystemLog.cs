using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class SystemLog : BaseEntity
{
    public SystemLogLevel LogLevel { get; set; }
    public string Source { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime LoggedAt { get; set; }
}
