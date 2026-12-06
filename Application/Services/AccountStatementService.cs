using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class AccountStatementService : IAccountStatementService
{
    private readonly IRepository<AccountStatement> _statements;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Transaction> _transactions;

    public AccountStatementService(IRepository<AccountStatement> statements, IRepository<Account> accounts, IRepository<Transaction> transactions)
    {
        _statements = statements;
        _accounts = accounts;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<AccountStatement>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AccountStatement> statements = await _statements.GetAllAsync(cancellationToken);
        return statements.OrderByDescending(s => s.CreatedAt).ToList();
    }

    public async Task<Result<AccountStatement>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AccountStatement? statement = await _statements.GetByIdAsync(id, cancellationToken);
        if (statement is null)
        {
            return Result<AccountStatement>.Failure("Account statement not found.");
        }

        return Result<AccountStatement>.Success(statement);
    }

    public async Task<Result<AccountStatement>> CreateAsync(AccountStatement statement, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(statement, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<AccountStatement>.Failure(validation.Error!);
        }

        statement.StatementMonth = new DateTime(statement.StatementMonth.Year, statement.StatementMonth.Month, 1);
        await _statements.AddAsync(statement, cancellationToken);
        return Result<AccountStatement>.Success(statement);
    }

    public async Task<Result<AccountStatement>> UpdateAsync(AccountStatement statement, CancellationToken cancellationToken = default)
    {
        AccountStatement? existing = await _statements.GetByIdAsync(statement.Id, cancellationToken);
        if (existing is null)
        {
            return Result<AccountStatement>.Failure("Account statement not found.");
        }

        Result validation = await ValidateAsync(statement, statement.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<AccountStatement>.Failure(validation.Error!);
        }

        statement.StatementMonth = new DateTime(statement.StatementMonth.Year, statement.StatementMonth.Month, 1);
        await _statements.UpdateAsync(statement, cancellationToken);
        return Result<AccountStatement>.Success(statement);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AccountStatement? statement = await _statements.GetByIdAsync(id, cancellationToken);
        if (statement is null)
        {
            return Result.Failure("Account statement not found.");
        }

        await _statements.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _statements.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<AccountStatement>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        HashSet<Guid> accountIds = accounts
            .Where(a => a.AccountNumber.Value.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Id)
            .ToHashSet();
        IReadOnlyList<AccountStatement> statements = await _statements.FindAsync(
            s => accountIds.Contains(s.AccountId)
                || s.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return statements.OrderByDescending(s => s.CreatedAt).ToList();
    }

    public async Task<Result<AccountStatement>> GenerateStatementAsync(Guid accountId, DateTime month, CancellationToken cancellationToken = default)
    {
        DateTime statementMonth = new(month.Year, month.Month, 1);
        Account? account = await _accounts.GetByIdAsync(accountId, cancellationToken);
        if (account is null)
        {
            return Result<AccountStatement>.Failure("Account not found.");
        }

        IReadOnlyList<AccountStatement> existing = await _statements.FindAsync(
            s => s.AccountId == accountId && s.StatementMonth == statementMonth, cancellationToken);
        if (existing.Count > 0)
        {
            return Result<AccountStatement>.Failure("A statement already exists for this account and month.");
        }

        IReadOnlyList<Transaction> transactions = await _transactions.FindAsync(
            t => t.AccountId == accountId && t.TransactionDate.Year == statementMonth.Year && t.TransactionDate.Month == statementMonth.Month, cancellationToken);
        decimal totalCredits = transactions
            .Where(t => t.TransactionType == TransactionType.Deposit || t.TransactionType == TransactionType.TransferIn || t.TransactionType == TransactionType.Interest)
            .Sum(t => t.Amount.Amount);
        decimal totalDebits = transactions
            .Where(t => t.TransactionType == TransactionType.Withdrawal || t.TransactionType == TransactionType.TransferOut || t.TransactionType == TransactionType.Fee)
            .Sum(t => t.Amount.Amount);
        decimal closingBalance = account.Balance.Amount;
        decimal openingBalance = closingBalance - totalCredits + totalDebits;
        AccountStatement statement = new()
        {
            AccountId = accountId,
            StatementMonth = statementMonth,
            OpeningBalance = openingBalance,
            ClosingBalance = closingBalance,
            TotalCredits = totalCredits,
            TotalDebits = totalDebits,
            TransactionCount = transactions.Count,
            GeneratedDate = DateTime.UtcNow,
            Status = AccountStatementStatus.Generated
        };
        await _statements.AddAsync(statement, cancellationToken);
        return Result<AccountStatement>.Success(statement);
    }

    public async Task<Result<AccountStatement>> SendAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AccountStatement? statement = await _statements.GetByIdAsync(id, cancellationToken);
        if (statement is null)
        {
            return Result<AccountStatement>.Failure("Account statement not found.");
        }

        if (statement.Status != AccountStatementStatus.Generated)
        {
            return Result<AccountStatement>.Failure("Only a generated statement can be sent.");
        }

        statement.Status = AccountStatementStatus.Sent;
        await _statements.UpdateAsync(statement, cancellationToken);
        return Result<AccountStatement>.Success(statement);
    }

    private async Task<Result> ValidateAsync(AccountStatement statement, Guid? excludeId, CancellationToken cancellationToken)
    {
        Account? account = await _accounts.GetByIdAsync(statement.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        if (statement.TransactionCount < 0)
        {
            return Result.Failure("Transaction count cannot be negative.");
        }

        DateTime statementMonth = new(statement.StatementMonth.Year, statement.StatementMonth.Month, 1);
        IReadOnlyList<AccountStatement> duplicates = await _statements.FindAsync(
            s => s.AccountId == statement.AccountId && s.StatementMonth == statementMonth && s.Id != excludeId, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("A statement already exists for this account and month.");
        }

        return Result.Success();
    }
}
