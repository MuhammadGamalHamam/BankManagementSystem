using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class CreditCardService : ICreditCardService
{
    private readonly IRepository<CreditCard> _cards;
    private readonly IRepository<CreditCardTransaction> _transactions;
    private readonly IRepository<RewardPoint> _rewardPoints;
    private readonly ICustomerRepository _customers;
    private readonly IAccountRepository _accounts;

    public CreditCardService(IRepository<CreditCard> cards, IRepository<CreditCardTransaction> transactions, IRepository<RewardPoint> rewardPoints, ICustomerRepository customers, IAccountRepository accounts)
    {
        _cards = cards;
        _transactions = transactions;
        _rewardPoints = rewardPoints;
        _customers = customers;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<CreditCard>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CreditCard> items = await _cards.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<CreditCard>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CreditCard? entity = await _cards.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<CreditCard>.Failure("Credit card not found.");
        }

        return Result<CreditCard>.Success(entity);
    }

    public async Task<Result<CreditCard>> CreateAsync(CreditCard entity, CancellationToken cancellationToken = default)
    {
        if (entity.CreditLimit <= 0)
        {
            return Result<CreditCard>.Failure("Credit limit must be greater than zero.");
        }

        if (entity.UsedCredit < 0)
        {
            return Result<CreditCard>.Failure("Used credit cannot be negative.");
        }

        if (entity.UsedCredit > entity.CreditLimit)
        {
            return Result<CreditCard>.Failure("Used credit cannot exceed credit limit.");
        }

        Customer? customer = await _customers.GetByIdAsync(entity.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<CreditCard>.Failure("Customer not found.");
        }

        Account? account = await _accounts.GetByIdAsync(entity.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<CreditCard>.Failure("Account not found.");
        }

        entity.AvailableCredit = entity.CreditLimit - entity.UsedCredit;
        entity.Status = CreditCardStatus.Active;
        await _cards.AddAsync(entity, cancellationToken);
        return Result<CreditCard>.Success(entity);
    }

    public async Task<Result<CreditCard>> UpdateAsync(CreditCard entity, CancellationToken cancellationToken = default)
    {
        CreditCard? existing = await _cards.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<CreditCard>.Failure("Credit card not found.");
        }

        await _cards.UpdateAsync(entity, cancellationToken);
        return Result<CreditCard>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CreditCard? entity = await _cards.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Credit card not found.");
        }

        await _cards.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _cards.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<CreditCardTransaction>> PurchaseAsync(Guid cardId, string merchant, decimal amount, CancellationToken cancellationToken = default)
    {
        CreditCard? card = await _cards.GetByIdAsync(cardId, cancellationToken);
        if (card is null)
        {
            return Result<CreditCardTransaction>.Failure("Credit card not found.");
        }

        if (string.IsNullOrWhiteSpace(merchant))
        {
            return Result<CreditCardTransaction>.Failure("Merchant name is required.");
        }

        try
        {
            card.Purchase(amount);
        }
        catch (ValidationException ex)
        {
            return Result<CreditCardTransaction>.Failure(ex.Message);
        }

        await _cards.UpdateAsync(card, cancellationToken);
        CreditCardTransaction transaction = new()
        {
            CreditCardId = card.Id,
            MerchantName = merchant,
            Amount = amount,
            TransactionDate = DateTime.UtcNow,
            Type = CreditCardTransactionType.Purchase,
            Status = CreditCardTransactionStatus.Completed
        };
        await _transactions.AddAsync(transaction, cancellationToken);
        int points = (int)(amount / 100);
        if (points > 0)
        {
            RewardPoint reward = new()
            {
                CustomerId = card.CustomerId,
                CreditCardId = card.Id,
                Points = points,
                Source = "Purchase at " + merchant,
                EarnedDate = DateTime.Today,
                ExpiryDate = DateTime.Today.AddYears(1),
                Status = RewardPointStatus.Active
            };
            await _rewardPoints.AddAsync(reward, cancellationToken);
        }

        return Result<CreditCardTransaction>.Success(transaction);
    }

    public async Task<Result<CreditCardTransaction>> ReverseAsync(Guid cardId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        CreditCard? card = await _cards.GetByIdAsync(cardId, cancellationToken);
        if (card is null)
        {
            return Result<CreditCardTransaction>.Failure("Credit card not found.");
        }

        CreditCardTransaction? original = await _transactions.GetByIdAsync(transactionId, cancellationToken);
        if (original is null)
        {
            return Result<CreditCardTransaction>.Failure("Credit card transaction not found.");
        }

        if (original.CreditCardId != cardId)
        {
            return Result<CreditCardTransaction>.Failure("Transaction does not belong to this card.");
        }

        if (original.Type != CreditCardTransactionType.Purchase || original.Status != CreditCardTransactionStatus.Completed)
        {
            return Result<CreditCardTransaction>.Failure("Only a completed purchase can be reversed.");
        }

        try
        {
            card.Reverse(original.Amount);
        }
        catch (ValidationException ex)
        {
            return Result<CreditCardTransaction>.Failure(ex.Message);
        }

        await _cards.UpdateAsync(card, cancellationToken);
        CreditCardTransaction refund = new()
        {
            CreditCardId = card.Id,
            MerchantName = original.MerchantName,
            Amount = original.Amount,
            TransactionDate = DateTime.UtcNow,
            Type = CreditCardTransactionType.Refund,
            Status = CreditCardTransactionStatus.Completed
        };
        await _transactions.AddAsync(refund, cancellationToken);
        return Result<CreditCardTransaction>.Success(refund);
    }

    public async Task<Result<CreditCardTransaction>> PayBillAsync(Guid cardId, decimal amount, CancellationToken cancellationToken = default)
    {
        CreditCard? card = await _cards.GetByIdAsync(cardId, cancellationToken);
        if (card is null)
        {
            return Result<CreditCardTransaction>.Failure("Credit card not found.");
        }

        if (amount <= 0)
        {
            return Result<CreditCardTransaction>.Failure("Amount must be greater than zero.");
        }

        if (card.Status != CreditCardStatus.Active)
        {
            return Result<CreditCardTransaction>.Failure("Credit card is not active.");
        }

        if (amount > card.UsedCredit)
        {
            return Result<CreditCardTransaction>.Failure("Payment cannot exceed used credit.");
        }

        card.Reverse(amount);
        await _cards.UpdateAsync(card, cancellationToken);
        CreditCardTransaction payment = new()
        {
            CreditCardId = card.Id,
            MerchantName = "BankSystem",
            Amount = amount,
            TransactionDate = DateTime.UtcNow,
            Type = CreditCardTransactionType.Payment,
            Status = CreditCardTransactionStatus.Completed
        };
        await _transactions.AddAsync(payment, cancellationToken);
        return Result<CreditCardTransaction>.Success(payment);
    }
    public async Task<IReadOnlyList<CreditCardTransaction>> ListTransactionsAsync(Guid cardId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CreditCardTransaction> transactions = await _transactions.FindAsync(t => t.CreditCardId == cardId, cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

}
