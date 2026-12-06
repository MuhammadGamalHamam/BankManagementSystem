using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class ATMTransaction : BaseEntity
{
    public Guid ATMId { get; set; }
    public Guid AccountId { get; set; }
    public Guid CardId { get; set; }
    public ATMTransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
}
