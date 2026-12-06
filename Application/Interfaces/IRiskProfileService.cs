using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IRiskProfileService
{
    Task<IReadOnlyList<RiskProfile>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<RiskProfile>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<RiskProfile>> CreateAsync(RiskProfile profile, CancellationToken cancellationToken = default);
    Task<Result<RiskProfile>> UpdateAsync(RiskProfile profile, CancellationToken cancellationToken = default);
    Task<Result<RiskProfile>> AssessAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
