using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class MobileBankingSession : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public DateTime LoginDate { get; set; }
    public DateTime? LogoutDate { get; set; }
    public MobileSessionStatus Status { get; set; }
}
