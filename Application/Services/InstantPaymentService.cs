using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class InstantPaymentService : IInstantPaymentService
{
    private const decimal MinimumFee = 10m;
    private const decimal FeeRate = 0.005m;
    private readonly IRepository<InstantPayment> _payments;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Transaction> _transactions;
    private readonly IRepository<AccountFreeze> _freezes;

    public InstantPaymentService(IRepository<InstantPayment> payments, IRepository<Account> accounts, IRepository<Transaction> transactions, IRepository<AccountFreeze> freezes)
    {
        _payments = payments;
        _accounts = accounts;
        _transactions = transactions;
        _freezes = freezes;
    }

    public async Task<IReadOnlyList<InstantPayment>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InstantPayment> payments = await _payments.GetAllAsync(cancellationToken);
        return payments.OrderByDescending(p => p.PaymentDate).ToList();
    }

    public async Task<Result<InstantPayment>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InstantPayment? payment = await _payments.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            return Result<InstantPayment>.Failure("Instant payment not found.");
        }

        return Result<InstantPayment>.Success(payment);
    }

    public async Task<Result<InstantPayment>> CreateAsync(InstantPayment payment, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(payment, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<InstantPayment>.Failure(validation.Error!);
        }

        payment.Fee = Math.Round(Math.Max(payment.Amount * FeeRate, MinimumFee), 2, MidpointRounding.AwayFromZero);
        payment.PaymentDate = DateTime.UtcNow;
        payment.Status = InstantPaymentStatus.Pending;
        await _payments.AddAsync(payment, cancellationToken);
        return Result<InstantPayment>.Success(payment);
    }

    public async Task<Result<InstantPayment>> UpdateAsync(InstantPayment payment, CancellationToken cancellationToken = default)
    {
        InstantPayment? existing = await _payments.GetByIdAsync(payment.Id, cancellationToken);
        if (existing is null)
        {
            return Result<InstantPayment>.Failure("Instant payment not found.");
        }

        Result validation = await ValidateAsync(payment, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<InstantPayment>.Failure(validation.Error!);
        }

        payment.Fee = Math.Round(Math.Max(payment.Amount * FeeRate, MinimumFee), 2, MidpointRounding.AwayFromZero);
        await _payments.UpdateAsync(payment, cancellationToken);
        return Result<InstantPayment>.Success(payment);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InstantPayment? payment = await _payments.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            return Result.Failure("Instant payment not found.");
        }

        await _payments.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _payments.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<InstantPayment>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<InstantPayment> payments = await _payments.FindAsync(
            p => p.Reference.Contains(term, StringComparison.OrdinalIgnoreCase)
                || p.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return payments.OrderByDescending(p => p.PaymentDate).ToList();
    }

    public async Task<Result<InstantPayment>> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InstantPayment? payment = await _payments.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            return Result<InstantPayment>.Failure("Instant payment not found.");
        }

        if (payment.Status != InstantPaymentStatus.Pending)
        {
            return Result<InstantPayment>.Failure("Only a pending instant payment can be executed.");
        }

        Account? sender = await _accounts.GetByIdAsync(payment.FromAccountId, cancellationToken);
        Account? receiver = await _accounts.GetByIdAsync(payment.ToAccountId, cancellationToken);
        if (sender is null || receiver is null)
        {
            return Result<InstantPayment>.Failure("Account not found or not active.");
        }

        if (sender.Status != AccountStatus.Active)
        {
            return Result<InstantPayment>.Failure("Account is not active.");
        }

        if (receiver.Status != AccountStatus.Active)
        {
            return Result<InstantPayment>.Failure("Account is not active.");
        }

        if (payment.FromAccountId == payment.ToAccountId)
        {
            return Result<InstantPayment>.Failure("Sender and receiver accounts must be different.");
        }

        if (sender.AccountType == AccountType.FixedDeposit)
        {
            return Result<InstantPayment>.Failure("Fixed deposit accounts do not allow direct withdrawals.");
        }

        IReadOnlyList<AccountFreeze> freezes = await _freezes.FindAsync(
            f => f.AccountId == sender.Id && f.Status == AccountFreezeStatus.Active, cancellationToken);
        if (freezes.Count > 0)
        {
            return Result<InstantPayment>.Failure("Account is frozen.");
        }

        decimal totalDebit = payment.Amount + payment.Fee;

        Transaction senderTransaction;
        try
        {
            senderTransaction = sender.Withdraw(new Money(totalDebit, sender.Currency), TransactionType.TransferOut);
        }
        catch (ValidationException ex)
        {
            return Result<InstantPayment>.Failure(ex.Message);
        }

        Transaction receiverTransaction;
        try
        {
            receiverTransaction = receiver.Deposit(new Money(payment.Amount, receiver.Currency), TransactionType.TransferIn);
        }
        catch (ValidationException ex)
        {
            return Result<InstantPayment>.Failure(ex.Message);
        }

        senderTransaction.Reference = payment.Reference;
        senderTransaction.Description = "Instant payment to account " + receiver.AccountNumber;
        await _transactions.AddAsync(senderTransaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(senderTransaction);

        receiverTransaction.Reference = payment.Reference;
        receiverTransaction.Description = "Instant payment from account " + sender.AccountNumber;
        await _transactions.AddAsync(receiverTransaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(receiverTransaction);

        await _accounts.UpdateAsync(sender, cancellationToken);
        await _accounts.UpdateAsync(receiver, cancellationToken);

        payment.Status = InstantPaymentStatus.Completed;
        await _payments.UpdateAsync(payment, cancellationToken);
        return Result<InstantPayment>.Success(payment);
    }

    private async Task<Result> ValidateAsync(InstantPayment payment, CancellationToken cancellationToken)
    {
        if (payment.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (payment.FromAccountId == payment.ToAccountId)
        {
            return Result.Failure("Sender and receiver accounts must be different.");
        }

        Account? sender = await _accounts.GetByIdAsync(payment.FromAccountId, cancellationToken);
        if (sender is null || sender.Status != AccountStatus.Active)
        {
            return Result.Failure("Account not found or not active.");
        }

        Account? receiver = await _accounts.GetByIdAsync(payment.ToAccountId, cancellationToken);
        if (receiver is null || receiver.Status != AccountStatus.Active)
        {
            return Result.Failure("Account not found or not active.");
        }

        if (string.IsNullOrWhiteSpace(payment.Reference))
        {
            return Result.Failure("Reference is required.");
        }

        return Result.Success();
    }
}
