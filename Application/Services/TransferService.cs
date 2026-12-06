using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class TransferService : ITransferService
{
    private readonly IRepository<Transfer> _transfers;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Transaction> _transactions;
    private readonly IAuditService? _auditService;

    public TransferService(IRepository<Transfer> transfers, IAccountRepository accounts, IRepository<Transaction> transactions, IAuditService? auditService = null)
    {
        _transfers = transfers;
        _accounts = accounts;
        _transactions = transactions;
        _auditService = auditService;
    }

    public async Task<IReadOnlyList<Transfer>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transfer> transfers = await _transfers.GetAllAsync(cancellationToken);
        return transfers.OrderByDescending(t => t.TransferDate).ToList();
    }

    public async Task<Result<Transfer>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Transfer? transfer = await _transfers.GetByIdAsync(id, cancellationToken);
        if (transfer is null)
        {
            return Result<Transfer>.Failure("Transfer not found.");
        }

        return Result<Transfer>.Success(transfer);
    }

    public async Task<Result<Transfer>> TransferAsync(Guid fromAccountId, Guid toAccountId, decimal amount, string reference, CancellationToken cancellationToken = default)
    {
        if (fromAccountId == toAccountId)
        {
            return Result<Transfer>.Failure("Source and destination accounts must be different.");
        }

        if (amount <= 0)
        {
            return Result<Transfer>.Failure("Amount must be greater than zero.");
        }

        Account? fromAccount = await _accounts.GetByIdAsync(fromAccountId, cancellationToken);
        if (fromAccount is null)
        {
            return Result<Transfer>.Failure("Source account not found.");
        }

        Account? toAccount = await _accounts.GetByIdAsync(toAccountId, cancellationToken);
        if (toAccount is null)
        {
            return Result<Transfer>.Failure("Destination account not found.");
        }

        if (fromAccount.Status != AccountStatus.Active)
        {
            return Result<Transfer>.Failure("Source account is not active.");
        }

        if (toAccount.Status != AccountStatus.Active)
        {
            return Result<Transfer>.Failure("Destination account is not active.");
        }

        Transaction transferOut;
        try
        {
            transferOut = fromAccount.Withdraw(new Money(amount, fromAccount.Currency), TransactionType.TransferOut);
        }
        catch (ValidationException ex)
        {
            return Result<Transfer>.Failure(ex.Message);
        }

        Transaction transferIn;
        try
        {
            transferIn = toAccount.Deposit(new Money(amount, toAccount.Currency), TransactionType.TransferIn);
        }
        catch (ValidationException ex)
        {
            return Result<Transfer>.Failure(ex.Message);
        }

        Transfer transfer = new()
        {
            FromAccountId = fromAccountId,
            ToAccountId = toAccountId,
            Amount = new Money(amount, fromAccount.Currency),
            Status = TransferStatus.Completed,
            TransferDate = DateTime.UtcNow,
            Reference = reference
        };
        await _transfers.AddAsync(transfer, cancellationToken);
        transferOut.Reference = reference;
        transferOut.Description = "Transfer to account " + toAccount.AccountNumber;
        await _transactions.AddAsync(transferOut, cancellationToken);
        AppEvents.RaiseTransactionPosted(transferOut);
        transferIn.Reference = reference;
        transferIn.Description = "Transfer from account " + fromAccount.AccountNumber;
        await _transactions.AddAsync(transferIn, cancellationToken);
        AppEvents.RaiseTransactionPosted(transferIn);
        await _accounts.UpdateAsync(fromAccount, cancellationToken);
        await _accounts.UpdateAsync(toAccount, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Created", "Transfer", transfer.Id.ToString(), $"Transfer {amount} from {fromAccount.AccountNumber} to {toAccount.AccountNumber}.", cancellationToken);
        }

        return Result<Transfer>.Success(transfer);
    }
}
