using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class LoanRestructure : BaseEntity
{
    public Guid LoanId { get; set; }
    public int OldTermMonths { get; set; }
    public int NewTermMonths { get; set; }
    public decimal OldRate { get; set; }
    public decimal NewRate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public RestructureStatus Status { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime? ApprovedAt { get; set; }
}
