using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class VaultService : IVaultService
{
    private readonly IRepository<VaultTransaction> _vault;
    private readonly IRepository<Branch> _branches;

    public VaultService(IRepository<VaultTransaction> vault, IRepository<Branch> branches)
    {
        _vault = vault;
        _branches = branches;
    }

    public async Task<IReadOnlyList<VaultTransaction>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<VaultTransaction> transactions = await _vault.GetAllAsync(cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    public async Task<IReadOnlyList<VaultTransaction>> ListByBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<VaultTransaction> transactions = await _vault.FindAsync(t => t.BranchId == branchId, cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    public async Task<Result<VaultTransaction>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        VaultTransaction? transaction = await _vault.GetByIdAsync(id, cancellationToken);
        if (transaction is null)
        {
            return Result<VaultTransaction>.Failure("Vault transaction not found.");
        }

        return Result<VaultTransaction>.Success(transaction);
    }

    public async Task<Result<VaultTransaction>> CashInAsync(Guid branchId, decimal amount, string description, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            return Result<VaultTransaction>.Failure("Amount must be greater than zero.");
        }

        Branch? branch = await _branches.GetByIdAsync(branchId, cancellationToken);
        if (branch is null)
        {
            return Result<VaultTransaction>.Failure("Branch not found.");
        }

        VaultTransaction transaction = new()
        {
            BranchId = branchId,
            TransactionType = VaultTransactionType.CashIn,
            Amount = amount,
            TransactionDate = DateTime.UtcNow,
            Description = description
        };
        await _vault.AddAsync(transaction, cancellationToken);
        return Result<VaultTransaction>.Success(transaction);
    }

    public async Task<Result<VaultTransaction>> CashOutAsync(Guid branchId, decimal amount, string description, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            return Result<VaultTransaction>.Failure("Amount must be greater than zero.");
        }

        Branch? branch = await _branches.GetByIdAsync(branchId, cancellationToken);
        if (branch is null)
        {
            return Result<VaultTransaction>.Failure("Branch not found.");
        }

        decimal position = await BranchCashPositionAsync(branchId, cancellationToken);
        if (amount > position)
        {
            return Result<VaultTransaction>.Failure("Insufficient cash in the vault.");
        }

        VaultTransaction transaction = new()
        {
            BranchId = branchId,
            TransactionType = VaultTransactionType.CashOut,
            Amount = amount,
            TransactionDate = DateTime.UtcNow,
            Description = description
        };
        await _vault.AddAsync(transaction, cancellationToken);
        return Result<VaultTransaction>.Success(transaction);
    }

    public async Task<decimal> BranchCashPositionAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<VaultTransaction> transactions = await _vault.FindAsync(t => t.BranchId == branchId, cancellationToken);
        decimal cashIn = transactions.Where(t => t.TransactionType == VaultTransactionType.CashIn).Sum(t => t.Amount);
        decimal cashOut = transactions.Where(t => t.TransactionType == VaultTransactionType.CashOut).Sum(t => t.Amount);
        return cashIn - cashOut;
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        VaultTransaction? transaction = await _vault.GetByIdAsync(id, cancellationToken);
        if (transaction is null)
        {
            return Result.Failure("Vault transaction not found.");
        }

        await _vault.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _vault.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
