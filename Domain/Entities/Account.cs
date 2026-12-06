using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Entities;

public abstract class Account : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid BranchId { get; set; }
    public AccountNumber AccountNumber { get; set; }
    public AccountType AccountType { get; set; }
    public string Currency { get; set; } = "EGP";
    public Money Balance { get; private set; } = Money.Zero("EGP");
    public AccountStatus Status { get; set; }
    public DateTime OpenedDate { get; set; }
    public decimal InterestRate { get; set; }
    public decimal OverdraftLimit { get; set; }

    private readonly List<Transaction> _transactions = new();
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    protected Account()
    {
    }

    protected Account(Guid id, Guid customerId, Guid branchId, AccountNumber accountNumber, string currency, Money balance, AccountStatus status, DateTime openedDate, decimal interestRate, decimal overdraftLimit)
    {
        Id = id;
        CustomerId = customerId;
        BranchId = branchId;
        AccountNumber = accountNumber;
        Currency = currency;
        Balance = balance;
        Status = status;
        OpenedDate = openedDate;
        InterestRate = interestRate;
        OverdraftLimit = overdraftLimit;
    }

    public virtual Transaction Deposit(Money amount, TransactionType type = TransactionType.Deposit)
    {
        if (amount.Amount <= 0)
        {
            throw new ValidationException("Amount must be greater than zero.");
        }

        if (Status != AccountStatus.Active)
        {
            throw new ValidationException("Account is not active.");
        }

        return ApplyDeposit(amount, type);
    }

    public virtual Transaction Withdraw(Money amount, TransactionType type = TransactionType.Withdrawal)
    {
        ValidateWithdrawalRequest(amount);
        ValidateWithdrawalBalance(amount);
        return ApplyWithdrawal(amount, type);
    }

    protected void ValidateWithdrawalRequest(Money amount)
    {
        if (amount.Amount <= 0)
        {
            throw new ValidationException("Amount must be greater than zero.");
        }

        if (Status != AccountStatus.Active)
        {
            throw new ValidationException("Account is not active.");
        }
    }

    protected virtual void ValidateWithdrawalBalance(Money amount)
    {
        if (Balance.Amount < amount.Amount)
        {
            throw new ValidationException("Insufficient balance.");
        }
    }

    protected Transaction ApplyDeposit(Money amount, TransactionType type)
    {
        Balance += amount;
        Transaction transaction = new()
        {
            AccountId = Id,
            TransactionType = type,
            Amount = amount,
            BalanceAfter = Balance,
            TransactionDate = DateTime.UtcNow
        };
        _transactions.Add(transaction);
        return transaction;
    }

    protected Transaction ApplyWithdrawal(Money amount, TransactionType type)
    {
        Balance -= amount;
        Transaction transaction = new()
        {
            AccountId = Id,
            TransactionType = type,
            Amount = amount,
            BalanceAfter = Balance,
            TransactionDate = DateTime.UtcNow
        };
        _transactions.Add(transaction);
        return transaction;
    }
}

public sealed class SavingsAccount : Account
{
    private SavingsAccount()
    {
        AccountType = AccountType.Savings;
    }

    public SavingsAccount(Guid id, Guid customerId, Guid branchId, AccountNumber accountNumber, string currency, Money balance, AccountStatus status, DateTime openedDate, decimal interestRate, decimal overdraftLimit)
        : base(id, customerId, branchId, accountNumber, currency, balance, status, openedDate, interestRate, overdraftLimit)
    {
        AccountType = AccountType.Savings;
    }

    public override Transaction Withdraw(Money amount, TransactionType type = TransactionType.Withdrawal)
    {
        if (Balance.Amount - amount.Amount < 100m)
        {
            throw new ValidationException("Balance would fall below the minimum balance of 100.");
        }

        return base.Withdraw(amount, type);
    }
}

public sealed class CheckingAccount : Account
{
    private CheckingAccount()
    {
        AccountType = AccountType.Checking;
    }

    public CheckingAccount(Guid id, Guid customerId, Guid branchId, AccountNumber accountNumber, string currency, Money balance, AccountStatus status, DateTime openedDate, decimal interestRate, decimal overdraftLimit)
        : base(id, customerId, branchId, accountNumber, currency, balance, status, openedDate, interestRate, overdraftLimit)
    {
        AccountType = AccountType.Checking;
    }

    public override Transaction Withdraw(Money amount, TransactionType type = TransactionType.Withdrawal)
    {
        ValidateWithdrawalRequest(amount);
        if (Balance.Amount - amount.Amount < -OverdraftLimit)
        {
            throw new ValidationException("Insufficient balance.");
        }

        return ApplyWithdrawal(amount, type);
    }
}

public sealed class FixedDepositAccount : Account
{
    private FixedDepositAccount()
    {
        AccountType = AccountType.FixedDeposit;
    }

    public FixedDepositAccount(Guid id, Guid customerId, Guid branchId, AccountNumber accountNumber, string currency, Money balance, AccountStatus status, DateTime openedDate, decimal interestRate, decimal overdraftLimit)
        : base(id, customerId, branchId, accountNumber, currency, balance, status, openedDate, interestRate, overdraftLimit)
    {
        AccountType = AccountType.FixedDeposit;
    }

    public override Transaction Deposit(Money amount, TransactionType type = TransactionType.Deposit)
    {
        if (amount.Amount <= 0)
        {
            throw new ValidationException("Amount must be greater than zero.");
        }

        if (Status != AccountStatus.Active)
        {
            throw new ValidationException("Account is not active.");
        }

        throw new ValidationException("Fixed deposit accounts do not accept direct deposits.");
    }

    public override Transaction Withdraw(Money amount, TransactionType type = TransactionType.Withdrawal)
    {
        throw new ValidationException("Fixed deposit accounts do not allow direct withdrawals.");
    }
}
