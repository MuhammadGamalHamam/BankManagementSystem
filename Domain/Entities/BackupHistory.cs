using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class BackupHistory : BaseEntity
{
    public Guid BackupJobId { get; set; }
    public string BackupFile { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public BackupStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
}
