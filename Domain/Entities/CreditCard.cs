using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class CreditCard : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid AccountId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public decimal AvailableCredit { get; set; }
    public decimal UsedCredit { get; set; }
    public decimal InterestRate { get; set; }
    public decimal MinimumDue { get; set; }
    public DateTime DueDate { get; set; }
    public CreditCardStatus Status { get; set; }
    public DateTime ExpiryDate { get; set; }

    public void Purchase(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ValidationException("Amount must be greater than zero.");
        }

        if (Status != CreditCardStatus.Active)
        {
            throw new ValidationException("Credit card is not active.");
        }

        if (amount > AvailableCredit)
        {
            throw new ValidationException("Amount exceeds available credit.");
        }

        AvailableCredit -= amount;
        UsedCredit += amount;
    }

    public void Reverse(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ValidationException("Amount must be greater than zero.");
        }

        if (amount > UsedCredit)
        {
            throw new ValidationException("Amount exceeds used credit.");
        }

        AvailableCredit += amount;
        UsedCredit -= amount;
    }
}
