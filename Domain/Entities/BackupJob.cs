namespace BankManagementSystem.Domain.Entities;

public class BackupJob : BaseEntity
{
    public string JobName { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public DateTime? LastRunDate { get; set; }
    public bool IsActive { get; set; }
}
