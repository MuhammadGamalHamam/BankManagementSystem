using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IAccountService
{
    Task<IReadOnlyList<Account>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Account>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Result<Account>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Account>> GetByNumberAsync(string accountNumber, CancellationToken cancellationToken = default);
    Task<Result<Account>> CreateAsync(Account account, CancellationToken cancellationToken = default);
    Task<Result<Account>> UpdateAsync(Account account, CancellationToken cancellationToken = default);
    Task<Result<Account>> CloseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Account>> FreezeAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Account>> UnfreezeAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
