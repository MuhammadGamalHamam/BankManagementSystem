using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class JointAccountPermissionService : IJointAccountPermissionService
{
    private readonly IRepository<JointAccountPermission> _permissions;
    private readonly IRepository<JointAccount> _jointAccounts;
    private readonly IRepository<AppUser> _appUsers;

    public JointAccountPermissionService(IRepository<JointAccountPermission> permissions, IRepository<JointAccount> jointAccounts, IRepository<AppUser> appUsers)
    {
        _permissions = permissions;
        _jointAccounts = jointAccounts;
        _appUsers = appUsers;
    }

    public async Task<IReadOnlyList<JointAccountPermission>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<JointAccountPermission> items = await _permissions.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<JointAccountPermission>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        JointAccountPermission? entity = await _permissions.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<JointAccountPermission>.Failure("Joint account permission not found.");
        }

        return Result<JointAccountPermission>.Success(entity);
    }

    public async Task<Result<JointAccountPermission>> CreateAsync(JointAccountPermission entity, CancellationToken cancellationToken = default)
    {
        JointAccount? jointAccount = await _jointAccounts.GetByIdAsync(entity.JointAccountId, cancellationToken);
        if (jointAccount is null)
        {
            return Result<JointAccountPermission>.Failure("Joint account not found.");
        }

        AppUser? appUser = await _appUsers.GetByIdAsync(entity.AppUserId, cancellationToken);
        if (appUser is null)
        {
            return Result<JointAccountPermission>.Failure("User not found.");
        }

        if (entity.PermissionLevel == JointPermissionLevel.WithdrawUpToLimit && (!entity.MaxWithdrawal.HasValue || entity.MaxWithdrawal.Value <= 0))
        {
            return Result<JointAccountPermission>.Failure("Maximum withdrawal is required for WithdrawUpToLimit permission.");
        }
        await _permissions.AddAsync(entity, cancellationToken);
        return Result<JointAccountPermission>.Success(entity);
    }

    public async Task<Result<JointAccountPermission>> UpdateAsync(JointAccountPermission entity, CancellationToken cancellationToken = default)
    {
        JointAccountPermission? existing = await _permissions.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<JointAccountPermission>.Failure("Joint account permission not found.");
        }

        await _permissions.UpdateAsync(entity, cancellationToken);
        return Result<JointAccountPermission>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        JointAccountPermission? entity = await _permissions.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Joint account permission not found.");
        }

        await _permissions.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _permissions.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<bool>> CanWithdrawAsync(Guid jointAccountId, Guid appUserId, decimal amount, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            return Result<bool>.Failure("Amount must be greater than zero.");
        }

        IReadOnlyList<JointAccountPermission> permissions = await _permissions.FindAsync(
            p => p.JointAccountId == jointAccountId && p.AppUserId == appUserId, cancellationToken);
        if (permissions.Count == 0)
        {
            return Result<bool>.Success(false);
        }

        JointAccountPermission permission = permissions[0];
        bool canWithdraw = permission.PermissionLevel switch
        {
            JointPermissionLevel.ViewOnly => false,
            JointPermissionLevel.WithdrawUpToLimit => permission.MaxWithdrawal.HasValue && amount <= permission.MaxWithdrawal.Value,
            JointPermissionLevel.Full => true,
            _ => false
        };
        return Result<bool>.Success(canWithdraw);
    }
}
