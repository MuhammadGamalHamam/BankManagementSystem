using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ICashLimitService
{
    Task<IReadOnlyList<BranchCashLimit>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<BranchCashLimit>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BranchCashLimit>> CreateAsync(BranchCashLimit limit, CancellationToken cancellationToken = default);
    Task<Result<BranchCashLimit>> UpdateAsync(BranchCashLimit limit, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BranchCashLimit>> SearchAsync(string term, CancellationToken cancellationToken = default);
}
