using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class AccountFreezeService : IAccountFreezeService
{
    private readonly IRepository<AccountFreeze> _freezes;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Employee> _employees;

    public AccountFreezeService(IRepository<AccountFreeze> freezes, IRepository<Account> accounts, IRepository<Employee> employees)
    {
        _freezes = freezes;
        _accounts = accounts;
        _employees = employees;
    }

    public async Task<IReadOnlyList<AccountFreeze>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AccountFreeze> freezes = await _freezes.GetAllAsync(cancellationToken);
        return freezes.OrderByDescending(f => f.FrozenDate).ToList();
    }

    public async Task<Result<AccountFreeze>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AccountFreeze? freeze = await _freezes.GetByIdAsync(id, cancellationToken);
        if (freeze is null)
        {
            return Result<AccountFreeze>.Failure("Account freeze not found.");
        }

        return Result<AccountFreeze>.Success(freeze);
    }

    public async Task<Result<AccountFreeze>> CreateAsync(AccountFreeze freeze, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(freeze, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<AccountFreeze>.Failure(validation.Error!);
        }

        if (freeze.FrozenDate == default)
        {
            freeze.FrozenDate = DateTime.UtcNow;
        }

        await _freezes.AddAsync(freeze, cancellationToken);
        return Result<AccountFreeze>.Success(freeze);
    }

    public async Task<Result<AccountFreeze>> UpdateAsync(AccountFreeze freeze, CancellationToken cancellationToken = default)
    {
        AccountFreeze? existing = await _freezes.GetByIdAsync(freeze.Id, cancellationToken);
        if (existing is null)
        {
            return Result<AccountFreeze>.Failure("Account freeze not found.");
        }

        Result validation = await ValidateAsync(freeze, freeze.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<AccountFreeze>.Failure(validation.Error!);
        }

        await _freezes.UpdateAsync(freeze, cancellationToken);
        return Result<AccountFreeze>.Success(freeze);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AccountFreeze? freeze = await _freezes.GetByIdAsync(id, cancellationToken);
        if (freeze is null)
        {
            return Result.Failure("Account freeze not found.");
        }

        await _freezes.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _freezes.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<AccountFreeze>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<AccountFreeze> freezes = await _freezes.FindAsync(
            f => f.Reason.Contains(term, StringComparison.OrdinalIgnoreCase)
                || f.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return freezes.OrderByDescending(f => f.FrozenDate).ToList();
    }

    public async Task<Result<AccountFreeze>> ReleaseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AccountFreeze? freeze = await _freezes.GetByIdAsync(id, cancellationToken);
        if (freeze is null)
        {
            return Result<AccountFreeze>.Failure("Account freeze not found.");
        }

        if (freeze.Status != AccountFreezeStatus.Active)
        {
            return Result<AccountFreeze>.Failure("Only an active freeze can be released.");
        }

        freeze.Status = AccountFreezeStatus.Released;
        freeze.ReleasedDate = DateTime.UtcNow;
        await _freezes.UpdateAsync(freeze, cancellationToken);
        return Result<AccountFreeze>.Success(freeze);
    }

    public async Task<bool> HasActiveFreezeAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AccountFreeze> freezes = await _freezes.FindAsync(
            f => f.AccountId == accountId && f.Status == AccountFreezeStatus.Active, cancellationToken);
        return freezes.Count > 0;
    }

    private async Task<Result> ValidateAsync(AccountFreeze freeze, Guid? excludeId, CancellationToken cancellationToken)
    {
        Account? account = await _accounts.GetByIdAsync(freeze.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        Employee? employee = await _employees.GetByIdAsync(freeze.FrozenBy, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found.");
        }

        if (string.IsNullOrWhiteSpace(freeze.Reason))
        {
            return Result.Failure("Reason is required.");
        }

        IReadOnlyList<AccountFreeze> duplicates = await _freezes.FindAsync(
            f => f.Id != excludeId && f.AccountId == freeze.AccountId && f.Status == AccountFreezeStatus.Active, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("Account already has an active freeze.");
        }

        return Result.Success();
    }
}
