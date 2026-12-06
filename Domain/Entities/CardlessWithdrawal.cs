using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class CardlessWithdrawal : BaseEntity
{
    public Guid AccountId { get; set; }
    public Guid? AtmId { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime ExpiryDate { get; set; }
    public CardlessWithdrawalStatus Status { get; set; }
    public DateTime? WithdrawnDate { get; set; }

    public void Redeem()
    {
        if (Status != CardlessWithdrawalStatus.Pending)
        {
            throw new ValidationException("Only a pending withdrawal can be redeemed.");
        }

        if (DateTime.UtcNow > ExpiryDate)
        {
            throw new ValidationException("Withdrawal code has expired.");
        }

        Status = CardlessWithdrawalStatus.Redeemed;
        WithdrawnDate = DateTime.UtcNow;
    }
}
