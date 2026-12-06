using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IFeeService
{
    Task<IReadOnlyList<Fee>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Fee>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<Result<Fee>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Fee>> CreateAsync(Fee fee, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
