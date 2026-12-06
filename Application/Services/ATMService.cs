using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class ATMService : IATMService
{
    private const decimal DailyWithdrawalLimit = 20000m;
    private readonly IRepository<ATM> _atms;
    private readonly IRepository<ATMTransaction> _atmTransactions;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Card> _cards;
    private readonly IRepository<Transaction> _transactions;

    public ATMService(IRepository<ATM> atms, IRepository<ATMTransaction> atmTransactions, IAccountRepository accounts, IRepository<Card> cards, IRepository<Transaction> transactions)
    {
        _atms = atms;
        _atmTransactions = atmTransactions;
        _accounts = accounts;
        _cards = cards;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<ATM>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ATM> atms = await _atms.GetAllAsync(cancellationToken);
        return atms.OrderBy(a => a.Location).ToList();
    }

    public async Task<Result<ATM>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ATM? atm = await _atms.GetByIdAsync(id, cancellationToken);
        if (atm is null)
        {
            return Result<ATM>.Failure("ATM not found.");
        }

        return Result<ATM>.Success(atm);
    }

    public async Task<Result<ATM>> CreateAsync(ATM atm, CancellationToken cancellationToken = default)
    {
        if (atm.CashAvailable < 0)
        {
            return Result<ATM>.Failure("Cash available cannot be negative.");
        }

        await _atms.AddAsync(atm, cancellationToken);
        return Result<ATM>.Success(atm);
    }

    public async Task<Result<ATM>> UpdateAsync(ATM atm, CancellationToken cancellationToken = default)
    {
        ATM? existing = await _atms.GetByIdAsync(atm.Id, cancellationToken);
        if (existing is null)
        {
            return Result<ATM>.Failure("ATM not found.");
        }

        if (atm.CashAvailable < 0)
        {
            return Result<ATM>.Failure("Cash available cannot be negative.");
        }

        await _atms.UpdateAsync(atm, cancellationToken);
        return Result<ATM>.Success(atm);
    }

    public async Task<Result<ATMTransaction>> WithdrawAsync(Guid atmId, Guid accountId, Guid cardId, decimal amount, CancellationToken cancellationToken = default)
    {
        ATM? atm = await _atms.GetByIdAsync(atmId, cancellationToken);
        if (atm is null)
        {
            return Result<ATMTransaction>.Failure("ATM not found.");
        }

        if (atm.Status != ATMStatus.Active)
        {
            return Result<ATMTransaction>.Failure("ATM is not active.");
        }

        Account? account = await _accounts.GetByIdAsync(accountId, cancellationToken);
        if (account is null)
        {
            return Result<ATMTransaction>.Failure("Account not found.");
        }

        Card? card = await _cards.GetByIdAsync(cardId, cancellationToken);
        if (card is null)
        {
            return Result<ATMTransaction>.Failure("Card not found.");
        }

        if (card.AccountId != accountId)
        {
            return Result<ATMTransaction>.Failure("Card does not belong to this account.");
        }

        if (card.Status != CardStatus.Active)
        {
            return Result<ATMTransaction>.Failure("Card is not active.");
        }

        if (account.Status != AccountStatus.Active)
        {
            return Result<ATMTransaction>.Failure("Account is not active.");
        }

        if (amount <= 0)
        {
            return Result<ATMTransaction>.Failure("Amount must be greater than zero.");
        }

        IReadOnlyList<Transaction> todayWithdrawals = await _transactions.FindAsync(
            t => t.AccountId == accountId && t.TransactionType == TransactionType.Withdrawal && t.TransactionDate.Date == DateTime.Today, cancellationToken);
        decimal withdrawnToday = todayWithdrawals.Sum(t => t.Amount.Amount);
        bool dailyLimitExceeded = withdrawnToday + amount > DailyWithdrawalLimit;

        Transaction transaction;
        try
        {
            transaction = account.Withdraw(new Money(amount, account.Currency));
        }
        catch (ValidationException ex)
        {
            return Result<ATMTransaction>.Failure(ex.Message);
        }

        if (dailyLimitExceeded)
        {
            return Result<ATMTransaction>.Failure("Daily withdrawal limit of 20000 exceeded.");
        }

        if (atm.CashAvailable < amount)
        {
            atm.Status = ATMStatus.OutOfCash;
            await _atms.UpdateAsync(atm, cancellationToken);
            return Result<ATMTransaction>.Failure("ATM is out of cash.");
        }

        atm.CashAvailable -= amount;
        await _atms.UpdateAsync(atm, cancellationToken);
        await _accounts.UpdateAsync(account, cancellationToken);
        ATMTransaction atmTransaction = new()
        {
            ATMId = atmId,
            AccountId = accountId,
            CardId = cardId,
            TransactionType = ATMTransactionType.Withdrawal,
            Amount = amount,
            TransactionDate = DateTime.UtcNow
        };
        await _atmTransactions.AddAsync(atmTransaction, cancellationToken);
        transaction.Reference = "ATM-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        transaction.Description = "ATM withdrawal";
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);
        return Result<ATMTransaction>.Success(atmTransaction);
    }

    public async Task<Result<ATMTransaction>> DepositAsync(Guid atmId, Guid accountId, Guid cardId, decimal amount, CancellationToken cancellationToken = default)
    {
        ATM? atm = await _atms.GetByIdAsync(atmId, cancellationToken);
        if (atm is null)
        {
            return Result<ATMTransaction>.Failure("ATM not found.");
        }

        if (atm.Status != ATMStatus.Active)
        {
            return Result<ATMTransaction>.Failure("ATM is not active.");
        }

        Account? account = await _accounts.GetByIdAsync(accountId, cancellationToken);
        if (account is null)
        {
            return Result<ATMTransaction>.Failure("Account not found.");
        }

        Card? card = await _cards.GetByIdAsync(cardId, cancellationToken);
        if (card is null)
        {
            return Result<ATMTransaction>.Failure("Card not found.");
        }

        if (card.AccountId != accountId)
        {
            return Result<ATMTransaction>.Failure("Card does not belong to this account.");
        }

        if (card.Status != CardStatus.Active)
        {
            return Result<ATMTransaction>.Failure("Card is not active.");
        }

        if (account.Status != AccountStatus.Active)
        {
            return Result<ATMTransaction>.Failure("Account is not active.");
        }

        if (amount <= 0)
        {
            return Result<ATMTransaction>.Failure("Amount must be greater than zero.");
        }

        Transaction transaction;
        try
        {
            transaction = account.Deposit(new Money(amount, account.Currency));
        }
        catch (ValidationException ex)
        {
            return Result<ATMTransaction>.Failure(ex.Message);
        }

        atm.CashAvailable += amount;
        await _atms.UpdateAsync(atm, cancellationToken);
        await _accounts.UpdateAsync(account, cancellationToken);
        ATMTransaction atmTransaction = new()
        {
            ATMId = atmId,
            AccountId = accountId,
            CardId = cardId,
            TransactionType = ATMTransactionType.Deposit,
            Amount = amount,
            TransactionDate = DateTime.UtcNow
        };
        await _atmTransactions.AddAsync(atmTransaction, cancellationToken);
        transaction.Reference = "ATM-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        transaction.Description = "ATM deposit";
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);
        return Result<ATMTransaction>.Success(atmTransaction);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ATM? atm = await _atms.GetByIdAsync(id, cancellationToken);
        if (atm is null)
        {
            return Result.Failure("ATM not found.");
        }

        await _atms.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _atms.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
