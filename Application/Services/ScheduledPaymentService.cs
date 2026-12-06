using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class ScheduledPaymentService : IScheduledPaymentService
{
    private readonly IRepository<ScheduledPayment> _payments;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Beneficiary> _beneficiaries;
    private readonly IRepository<Transaction> _transactions;

    public ScheduledPaymentService(IRepository<ScheduledPayment> payments, IRepository<Account> accounts, IRepository<Beneficiary> beneficiaries, IRepository<Transaction> transactions)
    {
        _payments = payments;
        _accounts = accounts;
        _beneficiaries = beneficiaries;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<ScheduledPayment>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ScheduledPayment> payments = await _payments.GetAllAsync(cancellationToken);
        return payments.OrderBy(p => p.PaymentDate).ToList();
    }

    public async Task<Result<ScheduledPayment>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ScheduledPayment? payment = await _payments.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            return Result<ScheduledPayment>.Failure("Scheduled payment not found.");
        }

        return Result<ScheduledPayment>.Success(payment);
    }

    public async Task<Result<ScheduledPayment>> CreateAsync(ScheduledPayment payment, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(payment, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ScheduledPayment>.Failure(validation.Error!);
        }

        await _payments.AddAsync(payment, cancellationToken);
        return Result<ScheduledPayment>.Success(payment);
    }

    public async Task<Result<ScheduledPayment>> UpdateAsync(ScheduledPayment payment, CancellationToken cancellationToken = default)
    {
        ScheduledPayment? existing = await _payments.GetByIdAsync(payment.Id, cancellationToken);
        if (existing is null)
        {
            return Result<ScheduledPayment>.Failure("Scheduled payment not found.");
        }

        Result validation = await ValidateAsync(payment, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ScheduledPayment>.Failure(validation.Error!);
        }

        await _payments.UpdateAsync(payment, cancellationToken);
        return Result<ScheduledPayment>.Success(payment);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ScheduledPayment? payment = await _payments.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            return Result.Failure("Scheduled payment not found.");
        }

        await _payments.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _payments.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<ScheduledPayment>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<ScheduledPayment> payments = await _payments.FindAsync(
            p => (p.Description != null && p.Description.Contains(term, StringComparison.OrdinalIgnoreCase))
                || p.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return payments.OrderBy(p => p.PaymentDate).ToList();
    }

    public async Task<Result<ScheduledPayment>> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ScheduledPayment? payment = await _payments.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            return Result<ScheduledPayment>.Failure("Scheduled payment not found.");
        }

        if (payment.Status != ScheduledPaymentStatus.Pending)
        {
            return Result<ScheduledPayment>.Failure("Only a pending payment can be executed.");
        }

        Account? account = await _accounts.GetByIdAsync(payment.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<ScheduledPayment>.Failure("Account not found.");
        }

        if (account.Status != AccountStatus.Active)
        {
            return Result<ScheduledPayment>.Failure("Account is not active.");
        }

        if (account.AccountType == AccountType.FixedDeposit)
        {
            return Result<ScheduledPayment>.Failure("Fixed deposit accounts do not allow direct withdrawals.");
        }

        Transaction transaction;
        try
        {
            transaction = account.Withdraw(new Money(payment.Amount, account.Currency), TransactionType.TransferOut);
        }
        catch (ValidationException ex)
        {
            return Result<ScheduledPayment>.Failure(ex.Message);
        }

        transaction.Reference = "SCH-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        transaction.Description = payment.Description ?? string.Empty;
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);
        await _accounts.UpdateAsync(account, cancellationToken);
        payment.Status = ScheduledPaymentStatus.Completed;
        await _payments.UpdateAsync(payment, cancellationToken);
        return Result<ScheduledPayment>.Success(payment);
    }

    public async Task<Result<ScheduledPayment>> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ScheduledPayment? payment = await _payments.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            return Result<ScheduledPayment>.Failure("Scheduled payment not found.");
        }

        if (payment.Status != ScheduledPaymentStatus.Pending)
        {
            return Result<ScheduledPayment>.Failure("Only a pending payment can be cancelled.");
        }

        payment.Status = ScheduledPaymentStatus.Cancelled;
        await _payments.UpdateAsync(payment, cancellationToken);
        return Result<ScheduledPayment>.Success(payment);
    }

    private async Task<Result> ValidateAsync(ScheduledPayment payment, CancellationToken cancellationToken)
    {
        if (payment.PaymentDate.Date <= DateTime.Today)
        {
            return Result.Failure("Payment date must be in the future.");
        }

        if (payment.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        Account? account = await _accounts.GetByIdAsync(payment.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        Beneficiary? beneficiary = await _beneficiaries.GetByIdAsync(payment.BeneficiaryId, cancellationToken);
        if (beneficiary is null)
        {
            return Result.Failure("Beneficiary not found.");
        }

        return Result.Success();
    }
}
