using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IInterestRateChangeService
{
    Task<IReadOnlyList<InterestRateChange>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<InterestRateChange>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InterestRateChange>> CreateAsync(InterestRateChange change, CancellationToken cancellationToken = default);
    Task<Result<InterestRateChange>> UpdateAsync(InterestRateChange change, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InterestRateChange>> SearchAsync(string term, CancellationToken cancellationToken = default);
}
