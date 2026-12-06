using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class DisputeService : IDisputeService
{
    private readonly IRepository<CardDispute> _disputes;
    private readonly IRepository<Card> _cards;
    private readonly IRepository<Transaction> _transactions;

    public DisputeService(IRepository<CardDispute> disputes, IRepository<Card> cards, IRepository<Transaction> transactions)
    {
        _disputes = disputes;
        _cards = cards;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<CardDispute>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardDispute> disputes = await _disputes.GetAllAsync(cancellationToken);
        return disputes.OrderByDescending(d => d.CreatedAt).ToList();
    }

    public async Task<Result<CardDispute>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardDispute? dispute = await _disputes.GetByIdAsync(id, cancellationToken);
        if (dispute is null)
        {
            return Result<CardDispute>.Failure("Card dispute not found.");
        }

        return Result<CardDispute>.Success(dispute);
    }

    public async Task<Result<CardDispute>> CreateAsync(CardDispute dispute, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(dispute, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CardDispute>.Failure(validation.Error!);
        }

        await _disputes.AddAsync(dispute, cancellationToken);
        return Result<CardDispute>.Success(dispute);
    }

    public async Task<Result<CardDispute>> UpdateAsync(CardDispute dispute, CancellationToken cancellationToken = default)
    {
        CardDispute? existing = await _disputes.GetByIdAsync(dispute.Id, cancellationToken);
        if (existing is null)
        {
            return Result<CardDispute>.Failure("Card dispute not found.");
        }

        Result validation = await ValidateAsync(dispute, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CardDispute>.Failure(validation.Error!);
        }

        await _disputes.UpdateAsync(dispute, cancellationToken);
        return Result<CardDispute>.Success(dispute);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardDispute? dispute = await _disputes.GetByIdAsync(id, cancellationToken);
        if (dispute is null)
        {
            return Result.Failure("Card dispute not found.");
        }

        await _disputes.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _disputes.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<CardDispute>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<CardDispute> disputes = await _disputes.FindAsync(
            d => d.Reason.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                || d.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return disputes.OrderByDescending(d => d.CreatedAt).ToList();
    }

    public async Task<Result<CardDispute>> ResolveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardDispute? dispute = await _disputes.GetByIdAsync(id, cancellationToken);
        if (dispute is null)
        {
            return Result<CardDispute>.Failure("Card dispute not found.");
        }

        if (dispute.Status != DisputeStatus.Open && dispute.Status != DisputeStatus.Investigating)
        {
            return Result<CardDispute>.Failure("Only an open or investigating dispute can be resolved.");
        }

        dispute.Status = DisputeStatus.Resolved;
        dispute.ResolvedAt = DateTime.UtcNow;
        await _disputes.UpdateAsync(dispute, cancellationToken);
        return Result<CardDispute>.Success(dispute);
    }

    public async Task<Result<CardDispute>> CloseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CardDispute? dispute = await _disputes.GetByIdAsync(id, cancellationToken);
        if (dispute is null)
        {
            return Result<CardDispute>.Failure("Card dispute not found.");
        }

        if (dispute.Status != DisputeStatus.Resolved)
        {
            return Result<CardDispute>.Failure("Only a resolved dispute can be closed.");
        }

        dispute.Status = DisputeStatus.Closed;
        await _disputes.UpdateAsync(dispute, cancellationToken);
        return Result<CardDispute>.Success(dispute);
    }

    private async Task<Result> ValidateAsync(CardDispute dispute, CancellationToken cancellationToken)
    {
        if (dispute.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        Card? card = await _cards.GetByIdAsync(dispute.CardId, cancellationToken);
        if (card is null)
        {
            return Result.Failure("Card not found.");
        }

        if (dispute.TransactionId.HasValue)
        {
            Transaction? transaction = await _transactions.GetByIdAsync(dispute.TransactionId.Value, cancellationToken);
            if (transaction is null)
            {
                return Result.Failure("Transaction not found.");
            }

            if (dispute.Amount > transaction.Amount.Amount)
            {
                return Result.Failure("Dispute amount cannot exceed the transaction amount.");
            }
        }

        return Result.Success();
    }
}
