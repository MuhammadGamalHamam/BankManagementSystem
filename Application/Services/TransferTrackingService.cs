using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class TransferTrackingService : ITransferTrackingService
{
    private readonly IRepository<TransferTrackingEvent> _events;
    private readonly IRepository<InternationalTransfer> _transfers;

    public TransferTrackingService(IRepository<TransferTrackingEvent> events, IRepository<InternationalTransfer> transfers)
    {
        _events = events;
        _transfers = transfers;
    }

    public async Task<IReadOnlyList<TransferTrackingEvent>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TransferTrackingEvent> events = await _events.GetAllAsync(cancellationToken);
        return events.OrderByDescending(e => e.EventDate).ToList();
    }

    public async Task<Result<TransferTrackingEvent>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TransferTrackingEvent? trackingEvent = await _events.GetByIdAsync(id, cancellationToken);
        if (trackingEvent is null)
        {
            return Result<TransferTrackingEvent>.Failure("Transfer tracking event not found.");
        }

        return Result<TransferTrackingEvent>.Success(trackingEvent);
    }

    public async Task<Result<TransferTrackingEvent>> CreateAsync(TransferTrackingEvent trackingEvent, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(trackingEvent, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<TransferTrackingEvent>.Failure(validation.Error!);
        }

        await _events.AddAsync(trackingEvent, cancellationToken);
        return Result<TransferTrackingEvent>.Success(trackingEvent);
    }

    public async Task<Result<TransferTrackingEvent>> UpdateAsync(TransferTrackingEvent trackingEvent, CancellationToken cancellationToken = default)
    {
        TransferTrackingEvent? existing = await _events.GetByIdAsync(trackingEvent.Id, cancellationToken);
        if (existing is null)
        {
            return Result<TransferTrackingEvent>.Failure("Transfer tracking event not found.");
        }

        Result validation = await ValidateAsync(trackingEvent, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<TransferTrackingEvent>.Failure(validation.Error!);
        }

        await _events.UpdateAsync(trackingEvent, cancellationToken);
        return Result<TransferTrackingEvent>.Success(trackingEvent);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TransferTrackingEvent? trackingEvent = await _events.GetByIdAsync(id, cancellationToken);
        if (trackingEvent is null)
        {
            return Result.Failure("Transfer tracking event not found.");
        }

        await _events.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _events.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<TransferTrackingEvent>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<TransferTrackingEvent> events = await _events.FindAsync(
            e => e.Location.Contains(term, StringComparison.OrdinalIgnoreCase)
                || (e.Notes != null && e.Notes.Contains(term, StringComparison.OrdinalIgnoreCase))
                || e.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return events.OrderByDescending(e => e.EventDate).ToList();
    }

    public async Task<Result<TransferTrackingEvent>> AddEventAsync(Guid transferId, TransferTrackingStatus status, string location, CancellationToken cancellationToken = default)
    {
        InternationalTransfer? transfer = await _transfers.GetByIdAsync(transferId, cancellationToken);
        if (transfer is null)
        {
            return Result<TransferTrackingEvent>.Failure("International transfer not found.");
        }

        if (string.IsNullOrWhiteSpace(location))
        {
            return Result<TransferTrackingEvent>.Failure("Location is required.");
        }

        TransferTrackingEvent trackingEvent = new()
        {
            InternationalTransferId = transferId,
            EventStatus = status,
            Location = location,
            EventDate = DateTime.UtcNow
        };
        await _events.AddAsync(trackingEvent, cancellationToken);
        return Result<TransferTrackingEvent>.Success(trackingEvent);
    }

    public async Task<IReadOnlyList<TransferTrackingEvent>> GetTimelineAsync(Guid transferId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TransferTrackingEvent> events = await _events.FindAsync(
            e => e.InternationalTransferId == transferId, cancellationToken);
        return events.OrderBy(e => e.EventDate).ToList();
    }

    private async Task<Result> ValidateAsync(TransferTrackingEvent trackingEvent, CancellationToken cancellationToken)
    {
        InternationalTransfer? transfer = await _transfers.GetByIdAsync(trackingEvent.InternationalTransferId, cancellationToken);
        if (transfer is null)
        {
            return Result.Failure("International transfer not found.");
        }

        if (string.IsNullOrWhiteSpace(trackingEvent.Location))
        {
            return Result.Failure("Location is required.");
        }

        return Result.Success();
    }
}
