using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class Card : BaseEntity
{
    public Guid AccountId { get; set; }
    public Guid CustomerId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public CardType CardType { get; set; }
    public DateTime ExpiryDate { get; set; }
    public CardStatus Status { get; set; }
    public decimal DailyLimit { get; set; }
    public decimal? CreditLimit { get; set; }

    public void Block()
    {
        if (Status != CardStatus.Active)
        {
            throw new ValidationException("Only an active card can be blocked.");
        }

        Status = CardStatus.Blocked;
    }

    public void Unblock()
    {
        if (Status != CardStatus.Blocked)
        {
            throw new ValidationException("Only a blocked card can be unblocked.");
        }

        Status = CardStatus.Active;
    }
}
