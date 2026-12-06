using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IWireTransferService
{
    Task<IReadOnlyList<WireTransfer>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<WireTransfer>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<WireTransfer>> CreateAsync(WireTransfer transfer, CancellationToken cancellationToken = default);
    Task<Result<WireTransfer>> UpdateAsync(WireTransfer transfer, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WireTransfer>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<WireTransfer>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<WireTransfer>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<WireTransfer>> CompleteAsync(Guid id, CancellationToken cancellationToken = default);
}
