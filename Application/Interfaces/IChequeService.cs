using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IChequeService
{
    Task<IReadOnlyList<Cheque>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Cheque>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<Result<Cheque>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Cheque>> CreateAsync(Cheque cheque, CancellationToken cancellationToken = default);
    Task<Result<Cheque>> ClearAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Cheque>> BounceAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Cheque>> CancelAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
