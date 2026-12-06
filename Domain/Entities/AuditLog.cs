namespace BankManagementSystem.Domain.Entities;

public class AuditLog : BaseEntity
{
    public string UserName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? PreviousHash { get; set; }
    public string? Hash { get; set; }
}
