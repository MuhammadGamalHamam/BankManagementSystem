using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class SmartAlert : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid? AccountId { get; set; }
    public SmartAlertType AlertType { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal TriggerValue { get; set; }
    public bool IsRead { get; set; }
}
