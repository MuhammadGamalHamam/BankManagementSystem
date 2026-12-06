using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IRateTierService
{
    Task<IReadOnlyList<InterestRateTier>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<InterestRateTier>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InterestRateTier>> CreateAsync(InterestRateTier tier, CancellationToken cancellationToken = default);
    Task<Result<InterestRateTier>> UpdateAsync(InterestRateTier tier, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InterestRateTier>> SearchAsync(string term, CancellationToken cancellationToken = default);
}
