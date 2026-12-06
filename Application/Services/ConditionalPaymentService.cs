using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class ConditionalPaymentService : IConditionalPaymentService
{
    private readonly IRepository<ConditionalScheduledPayment> _payments;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Transaction> _transactions;

    public ConditionalPaymentService(IRepository<ConditionalScheduledPayment> payments, IAccountRepository accounts, IRepository<Transaction> transactions)
    {
        _payments = payments;
        _accounts = accounts;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<ConditionalScheduledPayment>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ConditionalScheduledPayment> items = await _payments.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<ConditionalScheduledPayment>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ConditionalScheduledPayment? entity = await _payments.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<ConditionalScheduledPayment>.Failure("Conditional scheduled payment not found.");
        }

        return Result<ConditionalScheduledPayment>.Success(entity);
    }

    public async Task<Result<ConditionalScheduledPayment>> CreateAsync(ConditionalScheduledPayment entity, CancellationToken cancellationToken = default)
    {
        if (entity.Amount <= 0)
        {
            return Result<ConditionalScheduledPayment>.Failure("Amount must be greater than zero.");
        }

        if (entity.ConditionValue < 0)
        {
            return Result<ConditionalScheduledPayment>.Failure("Condition value cannot be negative.");
        }

        Account? account = await _accounts.GetByIdAsync(entity.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<ConditionalScheduledPayment>.Failure("Account not found.");
        }

        entity.Status = ConditionalPaymentStatus.Active;
        await _payments.AddAsync(entity, cancellationToken);
        return Result<ConditionalScheduledPayment>.Success(entity);
    }

    public async Task<Result<ConditionalScheduledPayment>> UpdateAsync(ConditionalScheduledPayment entity, CancellationToken cancellationToken = default)
    {
        ConditionalScheduledPayment? existing = await _payments.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<ConditionalScheduledPayment>.Failure("Conditional scheduled payment not found.");
        }

        await _payments.UpdateAsync(entity, cancellationToken);
        return Result<ConditionalScheduledPayment>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ConditionalScheduledPayment? entity = await _payments.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Conditional scheduled payment not found.");
        }

        await _payments.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _payments.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<int> ExecuteDueAsync(CancellationToken cancellationToken = default)
    {
        DateTime today = DateTime.Today;
        IReadOnlyList<ConditionalScheduledPayment> due = await _payments.FindAsync(
            p => p.Status == ConditionalPaymentStatus.Active && p.NextRunDate.Date <= today, cancellationToken);
        int executed = 0;
        foreach (ConditionalScheduledPayment payment in due)
        {
            Account? account = await _accounts.GetByIdAsync(payment.AccountId, cancellationToken);
            if (account is null)
            {
                payment.LastRunDate = today;
                payment.LastRunResult = "Failed: account not found.";
                await _payments.UpdateAsync(payment, cancellationToken);
                continue;
            }

            bool conditionMet = payment.ConditionType switch
            {
                ConditionalType.BalanceAbove => account.Balance.Amount > payment.ConditionValue,
                ConditionalType.SalaryReceived => (await _transactions.FindAsync(
                    t => t.AccountId == account.Id && t.TransactionType == TransactionType.Deposit
                        && t.TransactionDate.Year == today.Year && t.TransactionDate.Month == today.Month
                        && t.Description.Contains("Salary", StringComparison.OrdinalIgnoreCase), cancellationToken)).Count > 0,
                _ => false
            };
            if (!conditionMet)
            {
                payment.LastRunDate = today;
                payment.LastRunResult = "Failed: condition not met.";
                payment.NextRunDate = payment.NextRunDate.AddMonths(1);
                await _payments.UpdateAsync(payment, cancellationToken);
                continue;
            }

            Transaction transaction;
            try
            {
                transaction = account.Withdraw(new Money(payment.Amount, account.Currency), TransactionType.TransferOut);
            }
            catch (ValidationException ex)
            {
                payment.LastRunDate = today;
                payment.LastRunResult = "Failed: " + ex.Message;
                payment.NextRunDate = payment.NextRunDate.AddMonths(1);
                await _payments.UpdateAsync(payment, cancellationToken);
                continue;
            }

            transaction.Reference = "COND-" + payment.Id.ToString()[..8];
            transaction.Description = "Conditional payment to " + payment.PayeeName;
            await _transactions.AddAsync(transaction, cancellationToken);
            await _accounts.UpdateAsync(account, cancellationToken);
            payment.LastRunDate = today;
            payment.LastRunResult = "Paid";
            payment.NextRunDate = payment.NextRunDate.AddMonths(1);
            await _payments.UpdateAsync(payment, cancellationToken);
            executed++;
        }

        return executed;
    }
}
