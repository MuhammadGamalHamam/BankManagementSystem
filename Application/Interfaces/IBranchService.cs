using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IBranchService
{
    Task<IReadOnlyList<Branch>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<Branch>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Branch>> CreateAsync(Branch branch, CancellationToken cancellationToken = default);
    Task<Result<Branch>> UpdateAsync(Branch branch, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
