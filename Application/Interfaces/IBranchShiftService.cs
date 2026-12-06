using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IBranchShiftService
{
    Task<IReadOnlyList<BranchShift>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<BranchShift>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BranchShift>> CreateAsync(BranchShift shift, CancellationToken cancellationToken = default);
    Task<Result<BranchShift>> UpdateAsync(BranchShift shift, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BranchShift>> ListByBranchAsync(Guid branchId, CancellationToken cancellationToken = default);
    Task<Result<BranchShift>> CompleteAsync(Guid id, CancellationToken cancellationToken = default);
}
