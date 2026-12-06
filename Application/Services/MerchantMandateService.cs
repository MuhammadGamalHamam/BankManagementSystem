using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class MerchantMandateService : IMerchantMandateService
{
    private readonly IRepository<MerchantDebitMandate> _mandates;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<Transaction> _transactions;

    public MerchantMandateService(IRepository<MerchantDebitMandate> mandates, IRepository<Account> accounts, IRepository<Customer> customers, IRepository<Transaction> transactions)
    {
        _mandates = mandates;
        _accounts = accounts;
        _customers = customers;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<MerchantDebitMandate>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MerchantDebitMandate> mandates = await _mandates.GetAllAsync(cancellationToken);
        return mandates.OrderBy(m => m.NextDebitDate).ToList();
    }

    public async Task<Result<MerchantDebitMandate>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MerchantDebitMandate? mandate = await _mandates.GetByIdAsync(id, cancellationToken);
        if (mandate is null)
        {
            return Result<MerchantDebitMandate>.Failure("Merchant mandate not found.");
        }

        return Result<MerchantDebitMandate>.Success(mandate);
    }

    public async Task<Result<MerchantDebitMandate>> CreateAsync(MerchantDebitMandate mandate, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(mandate, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<MerchantDebitMandate>.Failure(validation.Error!);
        }

        mandate.Status = MerchantMandateStatus.Active;
        await _mandates.AddAsync(mandate, cancellationToken);
        return Result<MerchantDebitMandate>.Success(mandate);
    }

    public async Task<Result<MerchantDebitMandate>> UpdateAsync(MerchantDebitMandate mandate, CancellationToken cancellationToken = default)
    {
        MerchantDebitMandate? existing = await _mandates.GetByIdAsync(mandate.Id, cancellationToken);
        if (existing is null)
        {
            return Result<MerchantDebitMandate>.Failure("Merchant mandate not found.");
        }

        Result validation = await ValidateAsync(mandate, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<MerchantDebitMandate>.Failure(validation.Error!);
        }

        await _mandates.UpdateAsync(mandate, cancellationToken);
        return Result<MerchantDebitMandate>.Success(mandate);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MerchantDebitMandate? mandate = await _mandates.GetByIdAsync(id, cancellationToken);
        if (mandate is null)
        {
            return Result.Failure("Merchant mandate not found.");
        }

        await _mandates.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _mandates.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<MerchantDebitMandate>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<MerchantDebitMandate> mandates = await _mandates.FindAsync(
            m => m.MerchantName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || m.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return mandates.OrderBy(m => m.NextDebitDate).ToList();
    }

    public async Task<int> ExecuteDueAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MerchantDebitMandate> due = await _mandates.FindAsync(
            m => m.Status == MerchantMandateStatus.Active && m.NextDebitDate.Date <= DateTime.Today, cancellationToken);
        int executed = 0;
        foreach (MerchantDebitMandate mandate in due)
        {
            Account? account = await _accounts.GetByIdAsync(mandate.AccountId, cancellationToken);
            if (account is null || account.Status != AccountStatus.Active)
            {
                continue;
            }

            Transaction transaction;
            try
            {
                transaction = account.Withdraw(new Money(mandate.MaxAmount, account.Currency), TransactionType.Withdrawal);
            }
            catch (ValidationException)
            {
                continue;
            }

            transaction.Description = "Merchant mandate debit: " + mandate.MerchantName;
            await _transactions.AddAsync(transaction, cancellationToken);
            AppEvents.RaiseTransactionPosted(transaction);

            await _accounts.UpdateAsync(account, cancellationToken);

            mandate.NextDebitDate = mandate.NextDebitDate.AddMonths(1);
            await _mandates.UpdateAsync(mandate, cancellationToken);
            executed++;
        }

        return executed;
    }

    private async Task<Result> ValidateAsync(MerchantDebitMandate mandate, CancellationToken cancellationToken)
    {
        if (mandate.MaxAmount <= 0)
        {
            return Result.Failure("Max amount must be greater than zero.");
        }

        if (mandate.Frequency <= 0)
        {
            return Result.Failure("Frequency must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(mandate.MerchantName))
        {
            return Result.Failure("Merchant name is required.");
        }

        Customer? customer = await _customers.GetByIdAsync(mandate.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        Account? account = await _accounts.GetByIdAsync(mandate.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        return Result.Success();
    }
}
