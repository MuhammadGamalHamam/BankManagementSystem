using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IAccountFreezeService
{
    Task<IReadOnlyList<AccountFreeze>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<AccountFreeze>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<AccountFreeze>> CreateAsync(AccountFreeze freeze, CancellationToken cancellationToken = default);
    Task<Result<AccountFreeze>> UpdateAsync(AccountFreeze freeze, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AccountFreeze>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<AccountFreeze>> ReleaseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> HasActiveFreezeAsync(Guid accountId, CancellationToken cancellationToken = default);
}
