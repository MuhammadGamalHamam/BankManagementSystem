using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IInternationalTransferService
{
    Task<IReadOnlyList<InternationalTransfer>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<InternationalTransfer>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InternationalTransfer>> CreateAsync(InternationalTransfer transfer, CancellationToken cancellationToken = default);
    Task<Result<InternationalTransfer>> UpdateAsync(InternationalTransfer transfer, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InternationalTransfer>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<InternationalTransfer>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InternationalTransfer>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InternationalTransfer>> CompleteAsync(Guid id, CancellationToken cancellationToken = default);
}
