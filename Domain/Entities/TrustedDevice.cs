namespace BankManagementSystem.Domain.Entities;

public class TrustedDevice : BaseEntity
{
    public Guid AppUserId { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public string DeviceFingerprint { get; set; } = string.Empty;
    public DateTime LastUsedAt { get; set; }
    public bool IsTrusted { get; set; }
}
