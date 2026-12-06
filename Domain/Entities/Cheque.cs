using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class Cheque : BaseEntity
{
    public Guid AccountId { get; set; }
    public string ChequeNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public ChequeStatus Status { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime? ClearDate { get; set; }
}
