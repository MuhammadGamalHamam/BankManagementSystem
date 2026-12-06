using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IDirectDebitService
{
    Task<IReadOnlyList<DebitAuthorization>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<DebitAuthorization>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<DebitAuthorization>> CreateAsync(DebitAuthorization authorization, CancellationToken cancellationToken = default);
    Task<Result<DebitAuthorization>> UpdateAsync(DebitAuthorization authorization, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DebitAuthorization>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<DebitAuthorization>> SetActiveAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
}
