using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class CustomerComplaint : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ComplaintStatus Status { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? SlaDueDate { get; set; }
    public int EscalationLevel { get; set; }
}
