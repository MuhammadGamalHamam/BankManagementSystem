using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class CardlessWithdrawalService : ICardlessWithdrawalService
{
    private const int CodeExpiryMinutes = 15;
    private readonly IRepository<CardlessWithdrawal> _withdrawals;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Transaction> _transactions;

    public CardlessWithdrawalService(IRepository<CardlessWithdrawal> withdrawals, IRepository<Account> accounts, IRepository<Transaction> transactions)
    {
        _withdrawals = withdrawals;
        _accounts = accounts;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<CardlessWithdrawal>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardlessWithdrawal> withdrawals = await _withdrawals.GetAllAsync(cancellationToken);
        return withdrawals.OrderByDescending(w => w.ExpiryDate).ToList();
    }

    public async Task<Result<CardlessWithdrawal>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardlessWithdrawal? withdrawal = await _withdrawals.GetByIdAsync(id, cancellationToken);
        if (withdrawal is null)
        {
            return Result<CardlessWithdrawal>.Failure("Cardless withdrawal not found.");
        }

        return Result<CardlessWithdrawal>.Success(withdrawal);
    }

    public async Task<Result<CardlessWithdrawal>> CreateAsync(CardlessWithdrawal withdrawal, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(withdrawal, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CardlessWithdrawal>.Failure(validation.Error!);
        }

        withdrawal.Status = CardlessWithdrawalStatus.Pending;
        await _withdrawals.AddAsync(withdrawal, cancellationToken);
        return Result<CardlessWithdrawal>.Success(withdrawal);
    }

    public async Task<Result<CardlessWithdrawal>> UpdateAsync(CardlessWithdrawal withdrawal, CancellationToken cancellationToken = default)
    {
        CardlessWithdrawal? existing = await _withdrawals.GetByIdAsync(withdrawal.Id, cancellationToken);
        if (existing is null)
        {
            return Result<CardlessWithdrawal>.Failure("Cardless withdrawal not found.");
        }

        Result validation = await ValidateAsync(withdrawal, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CardlessWithdrawal>.Failure(validation.Error!);
        }

        await _withdrawals.UpdateAsync(withdrawal, cancellationToken);
        return Result<CardlessWithdrawal>.Success(withdrawal);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardlessWithdrawal? withdrawal = await _withdrawals.GetByIdAsync(id, cancellationToken);
        if (withdrawal is null)
        {
            return Result.Failure("Cardless withdrawal not found.");
        }

        await _withdrawals.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _withdrawals.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<CardlessWithdrawal>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<CardlessWithdrawal> withdrawals = await _withdrawals.FindAsync(
            w => w.Code.Contains(term, StringComparison.OrdinalIgnoreCase)
                || w.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return withdrawals.OrderByDescending(w => w.ExpiryDate).ToList();
    }

    public async Task<Result<CardlessWithdrawal>> RequestCodeAsync(Guid accountId, decimal amount, CancellationToken cancellationToken = default)
    {
        Account? account = await _accounts.GetByIdAsync(accountId, cancellationToken);
        if (account is null || account.Status != AccountStatus.Active)
        {
            return Result<CardlessWithdrawal>.Failure("Account not found or not active.");
        }

        if (amount <= 0)
        {
            return Result<CardlessWithdrawal>.Failure("Amount must be greater than zero.");
        }

        string code = await GenerateUniqueCodeAsync(cancellationToken);

        CardlessWithdrawal withdrawal = new()
        {
            AccountId = accountId,
            Code = code,
            Amount = amount,
            ExpiryDate = DateTime.UtcNow.AddMinutes(CodeExpiryMinutes),
            Status = CardlessWithdrawalStatus.Pending
        };
        await _withdrawals.AddAsync(withdrawal, cancellationToken);
        return Result<CardlessWithdrawal>.Success(withdrawal);
    }

    public async Task<Result<CardlessWithdrawal>> RedeemAsync(string code, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardlessWithdrawal> withdrawals = await _withdrawals.FindAsync(
            w => w.Code.Equals(code, StringComparison.OrdinalIgnoreCase), cancellationToken);
        CardlessWithdrawal? withdrawal = withdrawals.FirstOrDefault();
        if (withdrawal is null)
        {
            return Result<CardlessWithdrawal>.Failure("Cardless withdrawal not found.");
        }

        if (withdrawal.Status != CardlessWithdrawalStatus.Pending)
        {
            return Result<CardlessWithdrawal>.Failure("Only a pending withdrawal can be redeemed.");
        }

        if (DateTime.UtcNow > withdrawal.ExpiryDate)
        {
            withdrawal.Status = CardlessWithdrawalStatus.Expired;
            await _withdrawals.UpdateAsync(withdrawal, cancellationToken);
            return Result<CardlessWithdrawal>.Failure("Withdrawal code has expired.");
        }

        Account? account = await _accounts.GetByIdAsync(withdrawal.AccountId, cancellationToken);
        if (account is null || account.Status != AccountStatus.Active)
        {
            return Result<CardlessWithdrawal>.Failure("Account not found or not active.");
        }

        Transaction transaction;
        try
        {
            transaction = account.Withdraw(new Money(withdrawal.Amount, account.Currency), TransactionType.Withdrawal);
        }
        catch (ValidationException ex)
        {
            return Result<CardlessWithdrawal>.Failure(ex.Message);
        }

        transaction.Description = "Cardless withdrawal " + withdrawal.Code;
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);

        await _accounts.UpdateAsync(account, cancellationToken);

        try
        {
            withdrawal.Redeem();
        }
        catch (ValidationException ex)
        {
            return Result<CardlessWithdrawal>.Failure(ex.Message);
        }

        await _withdrawals.UpdateAsync(withdrawal, cancellationToken);
        return Result<CardlessWithdrawal>.Success(withdrawal);
    }

    public async Task<int> ExpireDueAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardlessWithdrawal> due = await _withdrawals.FindAsync(
            w => w.Status == CardlessWithdrawalStatus.Pending && w.ExpiryDate < DateTime.UtcNow, cancellationToken);
        foreach (CardlessWithdrawal withdrawal in due)
        {
            withdrawal.Status = CardlessWithdrawalStatus.Expired;
            await _withdrawals.UpdateAsync(withdrawal, cancellationToken);
        }

        return due.Count;
    }

    private async Task<string> GenerateUniqueCodeAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            string code = Random.Shared.Next(100000, 1000000).ToString();
            IReadOnlyList<CardlessWithdrawal> sameCode = await _withdrawals.FindAsync(
                w => w.Code.Equals(code, StringComparison.OrdinalIgnoreCase) && w.Status == CardlessWithdrawalStatus.Pending, cancellationToken);
            if (sameCode.Count == 0)
            {
                return code;
            }
        }
    }

    private async Task<Result> ValidateAsync(CardlessWithdrawal withdrawal, CancellationToken cancellationToken)
    {
        if (withdrawal.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(withdrawal.Code))
        {
            return Result.Failure("Code is required.");
        }

        Account? account = await _accounts.GetByIdAsync(withdrawal.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        IReadOnlyList<CardlessWithdrawal> sameCode = await _withdrawals.FindAsync(
            w => w.Code.Equals(withdrawal.Code, StringComparison.OrdinalIgnoreCase) && w.Id != withdrawal.Id, cancellationToken);
        if (sameCode.Count > 0)
        {
            return Result.Failure("Code already exists.");
        }

        return Result.Success();
    }
}
