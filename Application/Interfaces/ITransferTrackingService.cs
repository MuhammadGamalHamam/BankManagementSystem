using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ITransferTrackingService
{
    Task<IReadOnlyList<TransferTrackingEvent>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<TransferTrackingEvent>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<TransferTrackingEvent>> CreateAsync(TransferTrackingEvent trackingEvent, CancellationToken cancellationToken = default);
    Task<Result<TransferTrackingEvent>> UpdateAsync(TransferTrackingEvent trackingEvent, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransferTrackingEvent>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<TransferTrackingEvent>> AddEventAsync(Guid transferId, TransferTrackingStatus status, string location, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransferTrackingEvent>> GetTimelineAsync(Guid transferId, CancellationToken cancellationToken = default);
}
