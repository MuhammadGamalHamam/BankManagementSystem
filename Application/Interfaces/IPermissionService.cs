using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IPermissionService
{
    Task<IReadOnlyList<Permission>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<Permission>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Permission>> CreateAsync(Permission permission, CancellationToken cancellationToken = default);
    Task<Result<Permission>> UpdateAsync(Permission permission, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IsGrantedAsync(UserRole role, string permissionCode, CancellationToken cancellationToken = default);
    Task<Result<RolePermission>> GrantAsync(UserRole role, Guid permissionId, CancellationToken cancellationToken = default);
    Task<Result<RolePermission>> RevokeAsync(UserRole role, Guid permissionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RolePermission>> ListByRoleAsync(UserRole role, CancellationToken cancellationToken = default);
}
