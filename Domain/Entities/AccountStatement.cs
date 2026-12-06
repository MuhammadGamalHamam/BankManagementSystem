using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class AccountStatement : BaseEntity
{
    public Guid AccountId { get; set; }
    public DateTime StatementMonth { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal ClosingBalance { get; set; }
    public decimal TotalCredits { get; set; }
    public decimal TotalDebits { get; set; }
    public int TransactionCount { get; set; }
    public DateTime GeneratedDate { get; set; }
    public AccountStatementStatus Status { get; set; }
}
