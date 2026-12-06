using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class InternationalTransferService : IInternationalTransferService
{
    private const decimal MinimumFee = 50m;
    private const decimal FeeRate = 0.01m;
    private readonly IRepository<InternationalTransfer> _transfers;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Transaction> _transactions;
    private readonly IRepository<AccountFreeze> _freezes;

    public InternationalTransferService(IRepository<InternationalTransfer> transfers, IAccountRepository accounts, IRepository<Transaction> transactions, IRepository<AccountFreeze> freezes)
    {
        _transfers = transfers;
        _accounts = accounts;
        _transactions = transactions;
        _freezes = freezes;
    }

    public async Task<IReadOnlyList<InternationalTransfer>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InternationalTransfer> transfers = await _transfers.GetAllAsync(cancellationToken);
        return transfers.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public async Task<Result<InternationalTransfer>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InternationalTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<InternationalTransfer>.Failure("International transfer not found.");
        }

        return Result<InternationalTransfer>.Success(transfer);
    }

    public async Task<Result<InternationalTransfer>> CreateAsync(InternationalTransfer transfer, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(transfer, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<InternationalTransfer>.Failure(validation.Error!);
        }

        transfer.Fee = Math.Max(transfer.Amount.Amount * FeeRate, MinimumFee);
        await _transfers.AddAsync(transfer, cancellationToken);
        return Result<InternationalTransfer>.Success(transfer);
    }

    public async Task<Result<InternationalTransfer>> UpdateAsync(InternationalTransfer transfer, CancellationToken cancellationToken = default)
    {
        InternationalTransfer? existing = await _transfers.GetByIdAsync(transfer.Id, cancellationToken);
        if (existing is null)
        {
            return Result<InternationalTransfer>.Failure("International transfer not found.");
        }

        Result validation = await ValidateAsync(transfer, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<InternationalTransfer>.Failure(validation.Error!);
        }

        transfer.Fee = Math.Max(transfer.Amount.Amount * FeeRate, MinimumFee);
        await _transfers.UpdateAsync(transfer, cancellationToken);
        return Result<InternationalTransfer>.Success(transfer);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InternationalTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result.Failure("International transfer not found.");
        }

        await _transfers.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _transfers.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<InternationalTransfer>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<InternationalTransfer> transfers = await _transfers.FindAsync(
            t => t.Country.Contains(term, StringComparison.OrdinalIgnoreCase)
                || t.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return transfers.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public async Task<Result<InternationalTransfer>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InternationalTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<InternationalTransfer>.Failure("International transfer not found.");
        }

        if (transfer.Status != InternationalTransferStatus.Pending)
        {
            return Result<InternationalTransfer>.Failure("Only a pending transfer can be approved.");
        }

        transfer.Status = InternationalTransferStatus.Approved;
        await _transfers.UpdateAsync(transfer, cancellationToken);
        return Result<InternationalTransfer>.Success(transfer);
    }

    public async Task<Result<InternationalTransfer>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InternationalTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<InternationalTransfer>.Failure("International transfer not found.");
        }

        if (transfer.Status != InternationalTransferStatus.Pending)
        {
            return Result<InternationalTransfer>.Failure("Only a pending transfer can be rejected.");
        }

        transfer.Status = InternationalTransferStatus.Rejected;
        await _transfers.UpdateAsync(transfer, cancellationToken);
        return Result<InternationalTransfer>.Success(transfer);
    }

    public async Task<Result<InternationalTransfer>> CompleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InternationalTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<InternationalTransfer>.Failure("International transfer not found.");
        }

        if (transfer.Status != InternationalTransferStatus.Approved)
        {
            return Result<InternationalTransfer>.Failure("Only an approved transfer can be completed.");
        }

        Account? account = await _accounts.GetByIdAsync(transfer.FromAccountId, cancellationToken);
        if (account is null)
        {
            return Result<InternationalTransfer>.Failure("Account not found or not active.");
        }

        decimal totalDebit = transfer.Amount.Amount + transfer.Fee;
        if (account.Status != AccountStatus.Active)
        {
            return Result<InternationalTransfer>.Failure("Account is not active.");
        }

        IReadOnlyList<AccountFreeze> freezes = await _freezes.FindAsync(
            f => f.AccountId == account.Id && f.Status == AccountFreezeStatus.Active, cancellationToken);
        if (freezes.Count > 0)
        {
            return Result<InternationalTransfer>.Failure("Account is frozen.");
        }

        Transaction transaction;
        try
        {
            transaction = account.Withdraw(new Money(totalDebit, account.Currency), TransactionType.TransferOut);
        }
        catch (ValidationException ex)
        {
            return Result<InternationalTransfer>.Failure(ex.Message);
        }

        transaction.Reference = "INT-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        transaction.Description = "International transfer to " + transfer.Country;
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);
        await _accounts.UpdateAsync(account, cancellationToken);
        transfer.Status = InternationalTransferStatus.Completed;
        await _transfers.UpdateAsync(transfer, cancellationToken);
        return Result<InternationalTransfer>.Success(transfer);
    }

    private async Task<Result> ValidateAsync(InternationalTransfer transfer, CancellationToken cancellationToken)
    {
        if (transfer.Amount.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(transfer.Country))
        {
            return Result.Failure("Country is required.");
        }

        Account? account = await _accounts.GetByIdAsync(transfer.FromAccountId, cancellationToken);
        if (account is null || account.Status != AccountStatus.Active)
        {
            return Result.Failure("Account not found or not active.");
        }

        return Result.Success();
    }
}
