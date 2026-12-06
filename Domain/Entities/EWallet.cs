using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Entities;

public class EWallet : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string WalletNumber { get; set; } = string.Empty;
    public Money Balance { get; private set; } = Money.Zero("EGP");
    public decimal DailyLimit { get; set; }
    public EWalletStatus Status { get; set; }

    public EWallet()
    {
    }

    public EWallet(Guid id, Guid customerId, string walletNumber, Money balance, decimal dailyLimit, EWalletStatus status)
    {
        Id = id;
        CustomerId = customerId;
        WalletNumber = walletNumber;
        Balance = balance;
        DailyLimit = dailyLimit;
        Status = status;
    }

    public void Credit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ValidationException("Amount must be greater than zero.");
        }

        Balance += new Money(amount, Balance.Currency);
    }

    public void Charge(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ValidationException("Amount must be greater than zero.");
        }

        if (amount > Balance.Amount)
        {
            throw new ValidationException("Insufficient balance.");
        }

        Balance -= new Money(amount, Balance.Currency);
    }
}
