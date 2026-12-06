using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class CardService : ICardService
{
    private readonly IRepository<Card> _cards;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Customer> _customers;
    private readonly IAuditService? _auditService;

    public CardService(IRepository<Card> cards, IRepository<Account> accounts, IRepository<Customer> customers, IAuditService? auditService = null)
    {
        _cards = cards;
        _accounts = accounts;
        _customers = customers;
        _auditService = auditService;
    }

    public async Task<IReadOnlyList<Card>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Card> cards = await _cards.GetAllAsync(cancellationToken);
        return cards.OrderBy(c => c.CardNumber).ToList();
    }

    public async Task<IReadOnlyList<Card>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Card> cards = await _cards.FindAsync(c => c.CustomerId == customerId, cancellationToken);
        return cards.OrderBy(c => c.CardNumber).ToList();
    }

    public async Task<Result<Card>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Card? card = await _cards.GetByIdAsync(id, cancellationToken);
        if (card is null)
        {
            return Result<Card>.Failure("Card not found.");
        }

        return Result<Card>.Success(card);
    }

    public async Task<Result<Card>> CreateAsync(Card card, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(card, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Card>.Failure(validation.Error!);
        }

        await _cards.AddAsync(card, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Created", "Card", card.Id.ToString(), $"Card {card.CardNumber} created.", cancellationToken);
        }

        return Result<Card>.Success(card);
    }

    public async Task<Result<Card>> UpdateAsync(Card card, CancellationToken cancellationToken = default)
    {
        Card? existing = await _cards.GetByIdAsync(card.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Card>.Failure("Card not found.");
        }

        Result validation = await ValidateAsync(card, card.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Card>.Failure(validation.Error!);
        }

        await _cards.UpdateAsync(card, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Updated", "Card", card.Id.ToString(), $"Card {card.CardNumber} updated.", cancellationToken);
        }

        return Result<Card>.Success(card);
    }

    public async Task<Result<Card>> BlockAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Card? card = await _cards.GetByIdAsync(id, cancellationToken);
        if (card is null)
        {
            return Result<Card>.Failure("Card not found.");
        }

        try
        {
            card.Block();
        }
        catch (ValidationException ex)
        {
            return Result<Card>.Failure(ex.Message);
        }

        await _cards.UpdateAsync(card, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Updated", "Card", card.Id.ToString(), $"Card {card.CardNumber} blocked.", cancellationToken);
        }

        return Result<Card>.Success(card);
    }

    public async Task<Result<Card>> UnblockAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Card? card = await _cards.GetByIdAsync(id, cancellationToken);
        if (card is null)
        {
            return Result<Card>.Failure("Card not found.");
        }

        try
        {
            card.Unblock();
        }
        catch (ValidationException ex)
        {
            return Result<Card>.Failure(ex.Message);
        }

        await _cards.UpdateAsync(card, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Updated", "Card", card.Id.ToString(), $"Card {card.CardNumber} unblocked.", cancellationToken);
        }

        return Result<Card>.Success(card);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Card? card = await _cards.GetByIdAsync(id, cancellationToken);
        if (card is null)
        {
            return Result.Failure("Card not found.");
        }

        await _cards.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _cards.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(Card card, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(card.CardNumber))
        {
            return Result.Failure("Card number is required.");
        }

        if (card.ExpiryDate.Date <= DateTime.Today)
        {
            return Result.Failure("Expiry date must be in the future.");
        }

        if (card.CardType == CardType.Debit && card.CreditLimit is not null)
        {
            return Result.Failure("Credit limit applies only to credit cards.");
        }

        IReadOnlyList<Card> matches = await _cards.FindAsync(
            c => c.Id != excludeId && string.Equals(c.CardNumber, card.CardNumber, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (matches.Count > 0)
        {
            return Result.Failure("Card number already exists.");
        }

        Account? account = await _accounts.GetByIdAsync(card.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        Customer? customer = await _customers.GetByIdAsync(card.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        return Result.Success();
    }
}
