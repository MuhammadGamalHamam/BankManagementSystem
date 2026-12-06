using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class CardTransactionService : ICardTransactionService
{
    private readonly IRepository<CardTransaction> _transactions;
    private readonly IRepository<Card> _cards;

    public CardTransactionService(IRepository<CardTransaction> transactions, IRepository<Card> cards)
    {
        _transactions = transactions;
        _cards = cards;
    }

    public async Task<IReadOnlyList<CardTransaction>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardTransaction> transactions = await _transactions.GetAllAsync(cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    public async Task<Result<CardTransaction>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardTransaction? transaction = await _transactions.GetByIdAsync(id, cancellationToken);
        if (transaction is null)
        {
            return Result<CardTransaction>.Failure("Card transaction not found.");
        }

        return Result<CardTransaction>.Success(transaction);
    }

    public async Task<Result<CardTransaction>> CreateAsync(CardTransaction transaction, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(transaction, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CardTransaction>.Failure(validation.Error!);
        }

        await _transactions.AddAsync(transaction, cancellationToken);
        return Result<CardTransaction>.Success(transaction);
    }

    public async Task<Result<CardTransaction>> UpdateAsync(CardTransaction transaction, CancellationToken cancellationToken = default)
    {
        CardTransaction? existing = await _transactions.GetByIdAsync(transaction.Id, cancellationToken);
        if (existing is null)
        {
            return Result<CardTransaction>.Failure("Card transaction not found.");
        }

        Result validation = await ValidateAsync(transaction, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CardTransaction>.Failure(validation.Error!);
        }

        await _transactions.UpdateAsync(transaction, cancellationToken);
        return Result<CardTransaction>.Success(transaction);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardTransaction? transaction = await _transactions.GetByIdAsync(id, cancellationToken);
        if (transaction is null)
        {
            return Result.Failure("Card transaction not found.");
        }

        await _transactions.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _transactions.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<CardTransaction>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<CardTransaction> transactions = await _transactions.FindAsync(
            t => t.MerchantName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || t.Category.Contains(term, StringComparison.OrdinalIgnoreCase)
                || t.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    public async Task<Result<CardTransaction>> RefundAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardTransaction? transaction = await _transactions.GetByIdAsync(id, cancellationToken);
        if (transaction is null)
        {
            return Result<CardTransaction>.Failure("Card transaction not found.");
        }

        if (transaction.Status != CardTransactionStatus.Completed)
        {
            return Result<CardTransaction>.Failure("Only a completed transaction can be refunded.");
        }

        transaction.Status = CardTransactionStatus.Refunded;
        transaction.RefundedDate = DateTime.UtcNow;
        await _transactions.UpdateAsync(transaction, cancellationToken);
        return Result<CardTransaction>.Success(transaction);
    }

    private async Task<Result> ValidateAsync(CardTransaction transaction, CancellationToken cancellationToken)
    {
        if (transaction.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        Card? card = await _cards.GetByIdAsync(transaction.CardId, cancellationToken);
        if (card is null)
        {
            return Result.Failure("Card not found.");
        }

        if (string.IsNullOrWhiteSpace(transaction.MerchantName))
        {
            return Result.Failure("Merchant name is required.");
        }

        if (string.IsNullOrWhiteSpace(transaction.Currency) || transaction.Currency.Trim().Length != 3)
        {
            return Result.Failure("Currency is required and must be exactly 3 letters.");
        }

        if (string.IsNullOrWhiteSpace(transaction.Category))
        {
            return Result.Failure("Category is required.");
        }

        return Result.Success();
    }
}
