using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IJointAccountPermissionService
{
    Task<IReadOnlyList<JointAccountPermission>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<JointAccountPermission>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<JointAccountPermission>> CreateAsync(JointAccountPermission entity, CancellationToken cancellationToken = default);
    Task<Result<JointAccountPermission>> UpdateAsync(JointAccountPermission entity, CancellationToken cancellationToken = default);
    Task<Result<bool>> CanWithdrawAsync(Guid jointAccountId, Guid appUserId, decimal amount, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
