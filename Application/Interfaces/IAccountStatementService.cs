using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IAccountStatementService
{
    Task<IReadOnlyList<AccountStatement>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<AccountStatement>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<AccountStatement>> CreateAsync(AccountStatement statement, CancellationToken cancellationToken = default);
    Task<Result<AccountStatement>> UpdateAsync(AccountStatement statement, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AccountStatement>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<AccountStatement>> GenerateStatementAsync(Guid accountId, DateTime month, CancellationToken cancellationToken = default);
    Task<Result<AccountStatement>> SendAsync(Guid id, CancellationToken cancellationToken = default);
}
