using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ILeaveService
{
    Task<IReadOnlyList<StaffLeave>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<StaffLeave>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<StaffLeave>> CreateAsync(StaffLeave leave, CancellationToken cancellationToken = default);
    Task<Result<StaffLeave>> UpdateAsync(StaffLeave leave, CancellationToken cancellationToken = default);
    Task<Result<StaffLeave>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<StaffLeave>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<StaffLeave>> CancelAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
