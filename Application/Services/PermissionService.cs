using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class PermissionService : IPermissionService
{
    private readonly IRepository<Permission> _permissions;
    private readonly IRepository<RolePermission> _rolePermissions;

    public PermissionService(IRepository<Permission> permissions, IRepository<RolePermission> rolePermissions)
    {
        _permissions = permissions;
        _rolePermissions = rolePermissions;
    }

    public async Task<IReadOnlyList<Permission>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Permission> permissions = await _permissions.GetAllAsync(cancellationToken);
        return permissions.OrderBy(p => p.PermissionCode).ToList();
    }

    public async Task<Result<Permission>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Permission? permission = await _permissions.GetByIdAsync(id, cancellationToken);
        if (permission is null)
        {
            return Result<Permission>.Failure("Permission not found.");
        }

        return Result<Permission>.Success(permission);
    }

    public async Task<Result<Permission>> CreateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(permission.PermissionCode))
        {
            return Result<Permission>.Failure("Permission code is required.");
        }

        if (string.IsNullOrWhiteSpace(permission.Name))
        {
            return Result<Permission>.Failure("Permission name is required.");
        }

        if (string.IsNullOrWhiteSpace(permission.SectionKey))
        {
            return Result<Permission>.Failure("Section key is required.");
        }

        IReadOnlyList<Permission> duplicates = await _permissions.FindAsync(p => p.PermissionCode == permission.PermissionCode, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<Permission>.Failure("A permission with this code already exists.");
        }

        await _permissions.AddAsync(permission, cancellationToken);
        return Result<Permission>.Success(permission);
    }

    public async Task<Result<Permission>> UpdateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        Permission? existing = await _permissions.GetByIdAsync(permission.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Permission>.Failure("Permission not found.");
        }

        if (string.IsNullOrWhiteSpace(permission.PermissionCode))
        {
            return Result<Permission>.Failure("Permission code is required.");
        }

        if (string.IsNullOrWhiteSpace(permission.Name))
        {
            return Result<Permission>.Failure("Permission name is required.");
        }

        if (string.IsNullOrWhiteSpace(permission.SectionKey))
        {
            return Result<Permission>.Failure("Section key is required.");
        }

        IReadOnlyList<Permission> duplicates = await _permissions.FindAsync(p => p.PermissionCode == permission.PermissionCode && p.Id != permission.Id, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<Permission>.Failure("A permission with this code already exists.");
        }

        await _permissions.UpdateAsync(permission, cancellationToken);
        return Result<Permission>.Success(permission);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Permission? permission = await _permissions.GetByIdAsync(id, cancellationToken);
        if (permission is null)
        {
            return Result.Failure("Permission not found.");
        }

        await _permissions.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _permissions.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<bool> IsGrantedAsync(UserRole role, string permissionCode, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Permission> permissions = await _permissions.FindAsync(p => p.PermissionCode == permissionCode, cancellationToken);
        Permission? permission = permissions.FirstOrDefault();
        if (permission is null)
        {
            return false;
        }

        IReadOnlyList<RolePermission> grants = await _rolePermissions.FindAsync(rp => rp.Role == role && rp.PermissionId == permission.Id && rp.IsGranted, cancellationToken);
        return grants.Count > 0;
    }

    public async Task<Result<RolePermission>> GrantAsync(UserRole role, Guid permissionId, CancellationToken cancellationToken = default)
    {
        Permission? permission = await _permissions.GetByIdAsync(permissionId, cancellationToken);
        if (permission is null)
        {
            return Result<RolePermission>.Failure("Permission not found.");
        }

        IReadOnlyList<RolePermission> existingGrants = await _rolePermissions.FindAsync(rp => rp.Role == role && rp.PermissionId == permissionId, cancellationToken);
        RolePermission? existing = existingGrants.FirstOrDefault();
        if (existing is not null)
        {
            existing.IsGranted = true;
            await _rolePermissions.UpdateAsync(existing, cancellationToken);
            return Result<RolePermission>.Success(existing);
        }

        RolePermission grant = new()
        {
            PermissionId = permissionId,
            Role = role,
            IsGranted = true
        };
        await _rolePermissions.AddAsync(grant, cancellationToken);
        return Result<RolePermission>.Success(grant);
    }

    public async Task<Result<RolePermission>> RevokeAsync(UserRole role, Guid permissionId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<RolePermission> existingGrants = await _rolePermissions.FindAsync(rp => rp.Role == role && rp.PermissionId == permissionId, cancellationToken);
        RolePermission? existing = existingGrants.FirstOrDefault();
        if (existing is null)
        {
            return Result<RolePermission>.Failure("Permission grant not found.");
        }

        existing.IsGranted = false;
        await _rolePermissions.UpdateAsync(existing, cancellationToken);
        return Result<RolePermission>.Success(existing);
    }

    public async Task<IReadOnlyList<RolePermission>> ListByRoleAsync(UserRole role, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<RolePermission> grants = await _rolePermissions.FindAsync(rp => rp.Role == role, cancellationToken);
        return grants.OrderBy(rp => rp.PermissionId).ToList();
    }
}
