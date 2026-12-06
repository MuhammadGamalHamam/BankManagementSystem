using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class TransactionService : ITransactionService
{
    private const decimal DailyWithdrawalLimit = 20000m;
    private readonly IRepository<Transaction> _transactions;
    private readonly IAccountRepository _accounts;
    private readonly IAuditService? _auditService;
    private readonly IRepository<AccountFreeze>? _freezes;

    public TransactionService(IRepository<Transaction> transactions, IAccountRepository accounts, IAuditService? auditService = null, IRepository<AccountFreeze>? freezes = null)
    {
        _transactions = transactions;
        _accounts = accounts;
        _auditService = auditService;
        _freezes = freezes;
    }

    public async Task<bool> HasActiveFreezeAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        if (_freezes is null)
        {
            return false;
        }

        IReadOnlyList<AccountFreeze> freezes = await _freezes.FindAsync(
            f => f.AccountId == accountId && f.Status == AccountFreezeStatus.Active, cancellationToken);
        return freezes.Count > 0;
    }

    public async Task<IReadOnlyList<Transaction>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> transactions = await _transactions.GetAllAsync(cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    public async Task<IReadOnlyList<Transaction>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> transactions = await _transactions.FindAsync(t => t.AccountId == accountId, cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    public async Task<IReadOnlyList<Transaction>> ListTodayAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> transactions = await _transactions.FindAsync(t => t.TransactionDate.Date == DateTime.Today, cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    public async Task<Result<Transaction>> DepositAsync(Guid accountId, decimal amount, string description, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            return Result<Transaction>.Failure("Amount must be greater than zero.");
        }

        Account? account = await _accounts.GetByIdAsync(accountId, cancellationToken);
        if (account is null)
        {
            return Result<Transaction>.Failure("Account not found.");
        }

        if (account.Status != AccountStatus.Active)
        {
            return Result<Transaction>.Failure("Account is not active.");
        }

        Transaction transaction;
        try
        {
            transaction = account.Deposit(new Money(amount, account.Currency));
        }
        catch (ValidationException ex)
        {
            return Result<Transaction>.Failure(ex.Message);
        }

        transaction.Reference = "DEP-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        transaction.Description = description;
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);
        await _accounts.UpdateAsync(account, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Created", "Transaction", transaction.Id.ToString(), $"Deposit {amount} to account {account.AccountNumber}.", cancellationToken);
        }

        return Result<Transaction>.Success(transaction);
    }

    public async Task<Result<Transaction>> WithdrawAsync(Guid accountId, decimal amount, string description, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            return Result<Transaction>.Failure("Amount must be greater than zero.");
        }

        Account? account = await _accounts.GetByIdAsync(accountId, cancellationToken);
        if (account is null)
        {
            return Result<Transaction>.Failure("Account not found.");
        }

        if (account.Status != AccountStatus.Active)
        {
            return Result<Transaction>.Failure("Account is not active.");
        }

        if (await HasActiveFreezeAsync(accountId, cancellationToken))
        {
            return Result<Transaction>.Failure("Account is frozen.");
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
            return Result<Transaction>.Failure(ex.Message);
        }

        if (dailyLimitExceeded)
        {
            return Result<Transaction>.Failure("Daily withdrawal limit of 20000 exceeded.");
        }

        transaction.Reference = "WDR-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        transaction.Description = description;
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);
        await _accounts.UpdateAsync(account, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Created", "Transaction", transaction.Id.ToString(), $"Withdrawal {amount} from account {account.AccountNumber}.", cancellationToken);
        }

        return Result<Transaction>.Success(transaction);
    }
}
