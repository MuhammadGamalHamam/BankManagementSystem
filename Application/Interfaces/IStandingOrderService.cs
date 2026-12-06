using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IStandingOrderService
{
    Task<IReadOnlyList<StandingOrder>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<StandingOrder>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<StandingOrder>> CreateAsync(StandingOrder order, CancellationToken cancellationToken = default);
    Task<Result<StandingOrder>> UpdateAsync(StandingOrder order, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
