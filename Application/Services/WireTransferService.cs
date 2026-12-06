using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class WireTransferService : IWireTransferService
{
    private const decimal MinimumFee = 10m;
    private const decimal FeeRate = 0.005m;
    private readonly IRepository<WireTransfer> _transfers;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Transaction> _transactions;
    private readonly IRepository<AccountFreeze> _freezes;

    public WireTransferService(IRepository<WireTransfer> transfers, IRepository<Account> accounts, IRepository<Transaction> transactions, IRepository<AccountFreeze> freezes)
    {
        _transfers = transfers;
        _accounts = accounts;
        _transactions = transactions;
        _freezes = freezes;
    }

    public async Task<IReadOnlyList<WireTransfer>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<WireTransfer> transfers = await _transfers.GetAllAsync(cancellationToken);
        return transfers.OrderByDescending(t => t.TransferDate).ToList();
    }

    public async Task<Result<WireTransfer>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        WireTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<WireTransfer>.Failure("Wire transfer not found.");
        }

        return Result<WireTransfer>.Success(transfer);
    }

    public async Task<Result<WireTransfer>> CreateAsync(WireTransfer transfer, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(transfer, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<WireTransfer>.Failure(validation.Error!);
        }

        transfer.Fee = Math.Round(Math.Max(transfer.Amount.Amount * FeeRate, MinimumFee), 2, MidpointRounding.AwayFromZero);
        transfer.TransferDate = DateTime.UtcNow;
        transfer.Status = WireTransferStatus.Pending;
        await _transfers.AddAsync(transfer, cancellationToken);
        return Result<WireTransfer>.Success(transfer);
    }

    public async Task<Result<WireTransfer>> UpdateAsync(WireTransfer transfer, CancellationToken cancellationToken = default)
    {
        WireTransfer? existing = await _transfers.GetByIdAsync(transfer.Id, cancellationToken);
        if (existing is null)
        {
            return Result<WireTransfer>.Failure("Wire transfer not found.");
        }

        Result validation = await ValidateAsync(transfer, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<WireTransfer>.Failure(validation.Error!);
        }

        transfer.Fee = Math.Round(Math.Max(transfer.Amount.Amount * FeeRate, MinimumFee), 2, MidpointRounding.AwayFromZero);
        await _transfers.UpdateAsync(transfer, cancellationToken);
        return Result<WireTransfer>.Success(transfer);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        WireTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result.Failure("Wire transfer not found.");
        }

        await _transfers.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _transfers.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<WireTransfer>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<WireTransfer> transfers = await _transfers.FindAsync(
            t => t.Reference.Contains(term, StringComparison.OrdinalIgnoreCase)
                || t.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return transfers.OrderByDescending(t => t.TransferDate).ToList();
    }

    public async Task<Result<WireTransfer>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        WireTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<WireTransfer>.Failure("Wire transfer not found.");
        }

        if (transfer.Status != WireTransferStatus.Pending)
        {
            return Result<WireTransfer>.Failure("Only a pending transfer can be approved.");
        }

        transfer.Status = WireTransferStatus.Approved;
        await _transfers.UpdateAsync(transfer, cancellationToken);
        return Result<WireTransfer>.Success(transfer);
    }

    public async Task<Result<WireTransfer>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        WireTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<WireTransfer>.Failure("Wire transfer not found.");
        }

        if (transfer.Status != WireTransferStatus.Pending)
        {
            return Result<WireTransfer>.Failure("Only a pending transfer can be rejected.");
        }

        transfer.Status = WireTransferStatus.Rejected;
        await _transfers.UpdateAsync(transfer, cancellationToken);
        return Result<WireTransfer>.Success(transfer);
    }

    public async Task<Result<WireTransfer>> CompleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        WireTransfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<WireTransfer>.Failure("Wire transfer not found.");
        }

        if (transfer.Status != WireTransferStatus.Approved)
        {
            return Result<WireTransfer>.Failure("Only an approved transfer can be completed.");
        }

        Account? sender = await _accounts.GetByIdAsync(transfer.FromAccountId, cancellationToken);
        Account? receiver = await _accounts.GetByIdAsync(transfer.ToAccountId, cancellationToken);
        if (sender is null || receiver is null)
        {
            return Result<WireTransfer>.Failure("Account not found or not active.");
        }

        if (sender.Status != AccountStatus.Active)
        {
            return Result<WireTransfer>.Failure("Account is not active.");
        }

        if (receiver.Status != AccountStatus.Active)
        {
            return Result<WireTransfer>.Failure("Account is not active.");
        }

        if (transfer.FromAccountId == transfer.ToAccountId)
        {
            return Result<WireTransfer>.Failure("Sender and receiver accounts must be different.");
        }

        if (sender.AccountType == AccountType.FixedDeposit)
        {
            return Result<WireTransfer>.Failure("Fixed deposit accounts do not allow direct withdrawals.");
        }

        IReadOnlyList<AccountFreeze> freezes = await _freezes.FindAsync(
            f => f.AccountId == sender.Id && f.Status == AccountFreezeStatus.Active, cancellationToken);
        if (freezes.Count > 0)
        {
            return Result<WireTransfer>.Failure("Account is frozen.");
        }

        decimal totalDebit = transfer.Amount.Amount + transfer.Fee;

        Transaction senderTransaction;
        try
        {
            senderTransaction = sender.Withdraw(new Money(totalDebit, sender.Currency), TransactionType.TransferOut);
        }
        catch (ValidationException ex)
        {
            return Result<WireTransfer>.Failure(ex.Message);
        }

        Transaction receiverTransaction;
        try
        {
            receiverTransaction = receiver.Deposit(new Money(transfer.Amount.Amount, receiver.Currency), TransactionType.TransferIn);
        }
        catch (ValidationException ex)
        {
            return Result<WireTransfer>.Failure(ex.Message);
        }

        senderTransaction.Reference = transfer.Reference;
        senderTransaction.Description = "Wire transfer to account " + receiver.AccountNumber;
        await _transactions.AddAsync(senderTransaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(senderTransaction);

        receiverTransaction.Reference = transfer.Reference;
        receiverTransaction.Description = "Wire transfer from account " + sender.AccountNumber;
        await _transactions.AddAsync(receiverTransaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(receiverTransaction);

        await _accounts.UpdateAsync(sender, cancellationToken);
        await _accounts.UpdateAsync(receiver, cancellationToken);

        transfer.Status = WireTransferStatus.Completed;
        await _transfers.UpdateAsync(transfer, cancellationToken);
        return Result<WireTransfer>.Success(transfer);
    }

    private async Task<Result> ValidateAsync(WireTransfer transfer, CancellationToken cancellationToken)
    {
        if (transfer.Amount.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (transfer.FromAccountId == transfer.ToAccountId)
        {
            return Result.Failure("Sender and receiver accounts must be different.");
        }

        Account? sender = await _accounts.GetByIdAsync(transfer.FromAccountId, cancellationToken);
        if (sender is null || sender.Status != AccountStatus.Active)
        {
            return Result.Failure("Account not found or not active.");
        }

        Account? receiver = await _accounts.GetByIdAsync(transfer.ToAccountId, cancellationToken);
        if (receiver is null || receiver.Status != AccountStatus.Active)
        {
            return Result.Failure("Account not found or not active.");
        }

        if (string.IsNullOrWhiteSpace(transfer.Reference))
        {
            return Result.Failure("Reference is required.");
        }

        return Result.Success();
    }
}
