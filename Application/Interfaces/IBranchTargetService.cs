using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IBranchTargetService
{
    Task<IReadOnlyList<BranchTarget>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<BranchTarget>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BranchTarget>> CreateAsync(BranchTarget target, CancellationToken cancellationToken = default);
    Task<Result<BranchTarget>> UpdateAsync(BranchTarget target, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BranchTarget>> SearchAsync(string term, CancellationToken cancellationToken = default);
}
