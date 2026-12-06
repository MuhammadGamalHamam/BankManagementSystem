using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class DirectDebitEntryService : IDirectDebitEntryService
{
    private readonly IRepository<DirectDebit> _debits;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<Transaction> _transactions;
    private readonly IRepository<AccountFreeze> _freezes;

    public DirectDebitEntryService(IRepository<DirectDebit> debits, IRepository<Account> accounts, IRepository<Customer> customers, IRepository<Transaction> transactions, IRepository<AccountFreeze> freezes)
    {
        _debits = debits;
        _accounts = accounts;
        _customers = customers;
        _transactions = transactions;
        _freezes = freezes;
    }

    public async Task<IReadOnlyList<DirectDebit>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DirectDebit> debits = await _debits.GetAllAsync(cancellationToken);
        return debits.OrderByDescending(d => d.CreatedAt).ToList();
    }

    public async Task<Result<DirectDebit>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DirectDebit? debit = await _debits.GetByIdAsync(id, cancellationToken);
        if (debit is null)
        {
            return Result<DirectDebit>.Failure("Direct debit not found.");
        }

        return Result<DirectDebit>.Success(debit);
    }

    public async Task<Result<DirectDebit>> CreateAsync(DirectDebit debit, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(debit, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<DirectDebit>.Failure(validation.Error!);
        }

        await _debits.AddAsync(debit, cancellationToken);
        return Result<DirectDebit>.Success(debit);
    }

    public async Task<Result<DirectDebit>> UpdateAsync(DirectDebit debit, CancellationToken cancellationToken = default)
    {
        DirectDebit? existing = await _debits.GetByIdAsync(debit.Id, cancellationToken);
        if (existing is null)
        {
            return Result<DirectDebit>.Failure("Direct debit not found.");
        }

        Result validation = await ValidateAsync(debit, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<DirectDebit>.Failure(validation.Error!);
        }

        await _debits.UpdateAsync(debit, cancellationToken);
        return Result<DirectDebit>.Success(debit);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DirectDebit? debit = await _debits.GetByIdAsync(id, cancellationToken);
        if (debit is null)
        {
            return Result.Failure("Direct debit not found.");
        }

        await _debits.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _debits.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<DirectDebit>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<DirectDebit> debits = await _debits.FindAsync(
            d => d.PayeeName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || d.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return debits.OrderByDescending(d => d.CreatedAt).ToList();
    }

    public async Task<Result<DirectDebit>> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DirectDebit? debit = await _debits.GetByIdAsync(id, cancellationToken);
        if (debit is null)
        {
            return Result<DirectDebit>.Failure("Direct debit not found.");
        }

        if (debit.Status != DirectDebitStatus.Active)
        {
            return Result<DirectDebit>.Failure("Only an active direct debit can be executed.");
        }

        if (debit.NextDebitDate.Date > DateTime.Today)
        {
            return Result<DirectDebit>.Failure("Direct debit is not due yet.");
        }

        Account? account = await _accounts.GetByIdAsync(debit.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<DirectDebit>.Failure("Account not found.");
        }

        if (account.Status != AccountStatus.Active)
        {
            return Result<DirectDebit>.Failure("Account is not active.");
        }

        if (account.AccountType == AccountType.FixedDeposit)
        {
            return Result<DirectDebit>.Failure("Fixed deposit accounts do not allow direct withdrawals.");
        }

        IReadOnlyList<AccountFreeze> freezes = await _freezes.FindAsync(
            f => f.AccountId == account.Id && f.Status == AccountFreezeStatus.Active, cancellationToken);
        if (freezes.Count > 0)
        {
            return Result<DirectDebit>.Failure("Account is frozen.");
        }

        Transaction transaction;
        try
        {
            transaction = account.Withdraw(new Money(debit.Amount.Amount, account.Currency));
        }
        catch (ValidationException ex)
        {
            return Result<DirectDebit>.Failure(ex.Message);
        }

        transaction.Reference = "DDR-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        transaction.Description = "Direct debit to " + debit.PayeeName;
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);
        await _accounts.UpdateAsync(account, cancellationToken);
        debit.NextDebitDate = debit.Frequency == DirectDebitFrequency.Monthly
            ? debit.NextDebitDate.AddMonths(1)
            : debit.NextDebitDate.AddDays(7);
        await _debits.UpdateAsync(debit, cancellationToken);
        return Result<DirectDebit>.Success(debit);
    }

    public async Task<Result<DirectDebit>> PauseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DirectDebit? debit = await _debits.GetByIdAsync(id, cancellationToken);
        if (debit is null)
        {
            return Result<DirectDebit>.Failure("Direct debit not found.");
        }

        if (debit.Status != DirectDebitStatus.Active)
        {
            return Result<DirectDebit>.Failure("Only an active direct debit can be paused.");
        }

        debit.Status = DirectDebitStatus.Paused;
        await _debits.UpdateAsync(debit, cancellationToken);
        return Result<DirectDebit>.Success(debit);
    }

    public async Task<Result<DirectDebit>> ResumeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DirectDebit? debit = await _debits.GetByIdAsync(id, cancellationToken);
        if (debit is null)
        {
            return Result<DirectDebit>.Failure("Direct debit not found.");
        }

        if (debit.Status != DirectDebitStatus.Paused)
        {
            return Result<DirectDebit>.Failure("Only a paused direct debit can be resumed.");
        }

        debit.Status = DirectDebitStatus.Active;
        await _debits.UpdateAsync(debit, cancellationToken);
        return Result<DirectDebit>.Success(debit);
    }

    public async Task<Result<DirectDebit>> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DirectDebit? debit = await _debits.GetByIdAsync(id, cancellationToken);
        if (debit is null)
        {
            return Result<DirectDebit>.Failure("Direct debit not found.");
        }

        if (debit.Status != DirectDebitStatus.Active && debit.Status != DirectDebitStatus.Paused)
        {
            return Result<DirectDebit>.Failure("Only an active or paused direct debit can be cancelled.");
        }

        debit.Status = DirectDebitStatus.Cancelled;
        await _debits.UpdateAsync(debit, cancellationToken);
        return Result<DirectDebit>.Success(debit);
    }

    private async Task<Result> ValidateAsync(DirectDebit debit, CancellationToken cancellationToken)
    {
        if (debit.Amount.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(debit.PayeeName))
        {
            return Result.Failure("Payee name is required.");
        }

        Account? account = await _accounts.GetByIdAsync(debit.AccountId, cancellationToken);
        if (account is null || account.Status != AccountStatus.Active)
        {
            return Result.Failure("Account not found or not active.");
        }

        Customer? customer = await _customers.GetByIdAsync(debit.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        return Result.Success();
    }
}
