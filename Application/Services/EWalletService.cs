using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class EWalletService : IEWalletService
{
    private readonly IRepository<EWallet> _wallets;
    private readonly IRepository<EWalletTransaction> _walletTransactions;
    private readonly IRepository<Customer> _customers;

    public EWalletService(IRepository<EWallet> wallets, IRepository<EWalletTransaction> walletTransactions, IRepository<Customer> customers)
    {
        _wallets = wallets;
        _walletTransactions = walletTransactions;
        _customers = customers;
    }

    public async Task<IReadOnlyList<EWallet>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<EWallet> wallets = await _wallets.GetAllAsync(cancellationToken);
        return wallets.OrderBy(w => w.WalletNumber).ToList();
    }

    public async Task<Result<EWallet>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EWallet? wallet = await _wallets.GetByIdAsync(id, cancellationToken);
        if (wallet is null)
        {
            return Result<EWallet>.Failure("E-wallet not found.");
        }

        return Result<EWallet>.Success(wallet);
    }

    public async Task<Result<EWallet>> CreateAsync(EWallet wallet, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(wallet, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<EWallet>.Failure(validation.Error!);
        }

        wallet.Status = EWalletStatus.Active;
        await _wallets.AddAsync(wallet, cancellationToken);
        return Result<EWallet>.Success(wallet);
    }

    public async Task<Result<EWallet>> UpdateAsync(EWallet wallet, CancellationToken cancellationToken = default)
    {
        EWallet? existing = await _wallets.GetByIdAsync(wallet.Id, cancellationToken);
        if (existing is null)
        {
            return Result<EWallet>.Failure("E-wallet not found.");
        }

        Result validation = await ValidateAsync(wallet, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<EWallet>.Failure(validation.Error!);
        }

        await _wallets.UpdateAsync(wallet, cancellationToken);
        return Result<EWallet>.Success(wallet);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EWallet? wallet = await _wallets.GetByIdAsync(id, cancellationToken);
        if (wallet is null)
        {
            return Result.Failure("E-wallet not found.");
        }

        await _wallets.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _wallets.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<EWallet>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<EWallet> wallets = await _wallets.FindAsync(
            w => w.WalletNumber.Contains(term, StringComparison.OrdinalIgnoreCase)
                || w.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return wallets.OrderBy(w => w.WalletNumber).ToList();
    }

    public async Task<Result<EWallet>> TopUpAsync(Guid walletId, decimal amount, CancellationToken cancellationToken = default)
    {
        EWallet? wallet = await _wallets.GetByIdAsync(walletId, cancellationToken);
        if (wallet is null)
        {
            return Result<EWallet>.Failure("E-wallet not found.");
        }

        if (wallet.Status != EWalletStatus.Active)
        {
            return Result<EWallet>.Failure("E-wallet is not active.");
        }

        try
        {
            wallet.Credit(amount);
        }
        catch (ValidationException ex)
        {
            return Result<EWallet>.Failure(ex.Message);
        }

        await _wallets.UpdateAsync(wallet, cancellationToken);

        EWalletTransaction transaction = new()
        {
            WalletId = wallet.Id,
            Type = EWalletTransactionType.TopUp,
            Amount = amount,
            BalanceAfter = wallet.Balance.Amount,
            Description = "Wallet top-up",
            TransactionDate = DateTime.UtcNow
        };
        await _walletTransactions.AddAsync(transaction, cancellationToken);
        return Result<EWallet>.Success(wallet);
    }

    public async Task<Result<EWallet>> PayAsync(Guid walletId, decimal amount, string description, CancellationToken cancellationToken = default)
    {
        EWallet? wallet = await _wallets.GetByIdAsync(walletId, cancellationToken);
        if (wallet is null)
        {
            return Result<EWallet>.Failure("E-wallet not found.");
        }

        if (wallet.Status != EWalletStatus.Active)
        {
            return Result<EWallet>.Failure("E-wallet is not active.");
        }

        if (amount > wallet.DailyLimit)
        {
            return Result<EWallet>.Failure("Amount exceeds the daily limit.");
        }

        try
        {
            wallet.Charge(amount);
        }
        catch (ValidationException ex)
        {
            return Result<EWallet>.Failure(ex.Message);
        }

        await _wallets.UpdateAsync(wallet, cancellationToken);

        EWalletTransaction transaction = new()
        {
            WalletId = wallet.Id,
            Type = EWalletTransactionType.Payment,
            Amount = amount,
            BalanceAfter = wallet.Balance.Amount,
            Description = string.IsNullOrWhiteSpace(description) ? "Wallet payment" : description,
            TransactionDate = DateTime.UtcNow
        };
        await _walletTransactions.AddAsync(transaction, cancellationToken);
        return Result<EWallet>.Success(wallet);
    }

    public async Task<IReadOnlyList<EWalletTransaction>> ListTransactionsAsync(Guid walletId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<EWalletTransaction> transactions = await _walletTransactions.FindAsync(
            t => t.WalletId == walletId, cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    private async Task<Result> ValidateAsync(EWallet wallet, CancellationToken cancellationToken)
    {
        if (wallet.DailyLimit < 0)
        {
            return Result.Failure("Daily limit cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(wallet.WalletNumber))
        {
            return Result.Failure("Wallet number is required.");
        }

        Customer? customer = await _customers.GetByIdAsync(wallet.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        IReadOnlyList<EWallet> sameNumber = await _wallets.FindAsync(
            w => w.WalletNumber.Equals(wallet.WalletNumber, StringComparison.OrdinalIgnoreCase) && w.Id != wallet.Id, cancellationToken);
        if (sameNumber.Count > 0)
        {
            return Result.Failure("Wallet number already exists.");
        }

        return Result.Success();
    }
}
