using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class OverdraftFacilityService : IOverdraftFacilityService
{
    private readonly IRepository<OverdraftFacility> _facilities;
    private readonly IRepository<Account> _accounts;

    public OverdraftFacilityService(IRepository<OverdraftFacility> facilities, IRepository<Account> accounts)
    {
        _facilities = facilities;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<OverdraftFacility>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<OverdraftFacility> facilities = await _facilities.GetAllAsync(cancellationToken);
        return facilities.OrderByDescending(f => f.CreatedAt).ToList();
    }

    public async Task<Result<OverdraftFacility>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        OverdraftFacility? facility = await _facilities.GetByIdAsync(id, cancellationToken);
        if (facility is null)
        {
            return Result<OverdraftFacility>.Failure("Overdraft facility not found.");
        }

        return Result<OverdraftFacility>.Success(facility);
    }

    public async Task<Result<OverdraftFacility>> CreateAsync(OverdraftFacility facility, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(facility, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<OverdraftFacility>.Failure(validation.Error!);
        }

        await _facilities.AddAsync(facility, cancellationToken);
        return Result<OverdraftFacility>.Success(facility);
    }

    public async Task<Result<OverdraftFacility>> UpdateAsync(OverdraftFacility facility, CancellationToken cancellationToken = default)
    {
        OverdraftFacility? existing = await _facilities.GetByIdAsync(facility.Id, cancellationToken);
        if (existing is null)
        {
            return Result<OverdraftFacility>.Failure("Overdraft facility not found.");
        }

        Result validation = await ValidateAsync(facility, facility.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<OverdraftFacility>.Failure(validation.Error!);
        }

        await _facilities.UpdateAsync(facility, cancellationToken);
        return Result<OverdraftFacility>.Success(facility);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        OverdraftFacility? facility = await _facilities.GetByIdAsync(id, cancellationToken);
        if (facility is null)
        {
            return Result.Failure("Overdraft facility not found.");
        }

        await _facilities.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _facilities.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<OverdraftFacility>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        HashSet<Guid> accountIds = accounts
            .Where(a => a.AccountNumber.Value.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Id)
            .ToHashSet();
        IReadOnlyList<OverdraftFacility> facilities = await _facilities.FindAsync(
            f => accountIds.Contains(f.AccountId)
                || f.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return facilities.OrderByDescending(f => f.CreatedAt).ToList();
    }

    public async Task<Result<OverdraftFacility>> RevokeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        OverdraftFacility? facility = await _facilities.GetByIdAsync(id, cancellationToken);
        if (facility is null)
        {
            return Result<OverdraftFacility>.Failure("Overdraft facility not found.");
        }

        if (facility.Status != OverdraftFacilityStatus.Active)
        {
            return Result<OverdraftFacility>.Failure("Only an active overdraft facility can be revoked.");
        }

        facility.Status = OverdraftFacilityStatus.Revoked;
        await _facilities.UpdateAsync(facility, cancellationToken);
        return Result<OverdraftFacility>.Success(facility);
    }

    public async Task<Result<OverdraftFacility>> ExpireAsync(Guid id, CancellationToken cancellationToken = default)
    {
        OverdraftFacility? facility = await _facilities.GetByIdAsync(id, cancellationToken);
        if (facility is null)
        {
            return Result<OverdraftFacility>.Failure("Overdraft facility not found.");
        }

        if (facility.Status != OverdraftFacilityStatus.Active)
        {
            return Result<OverdraftFacility>.Failure("Only an active overdraft facility can be expired.");
        }

        facility.Status = OverdraftFacilityStatus.Expired;
        await _facilities.UpdateAsync(facility, cancellationToken);
        return Result<OverdraftFacility>.Success(facility);
    }

    private async Task<Result> ValidateAsync(OverdraftFacility facility, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (facility.LimitAmount <= 0)
        {
            return Result.Failure("Limit amount must be greater than zero.");
        }

        if (facility.InterestRate < 0 || facility.InterestRate > 50)
        {
            return Result.Failure("Interest rate must be between 0 and 50.");
        }

        if (facility.ExpiryDate <= facility.StartDate)
        {
            return Result.Failure("Expiry date must be after start date.");
        }

        Account? account = await _accounts.GetByIdAsync(facility.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        IReadOnlyList<OverdraftFacility> active = await _facilities.FindAsync(
            f => f.AccountId == facility.AccountId && f.Status == OverdraftFacilityStatus.Active && f.Id != excludeId, cancellationToken);
        if (active.Count > 0)
        {
            return Result.Failure("Account already has an active overdraft facility.");
        }

        return Result.Success();
    }
}
