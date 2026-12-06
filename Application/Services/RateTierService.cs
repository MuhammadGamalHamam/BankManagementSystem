using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class RateTierService : IRateTierService
{
    private readonly IRepository<InterestRateTier> _tiers;

    public RateTierService(IRepository<InterestRateTier> tiers)
    {
        _tiers = tiers;
    }

    public async Task<IReadOnlyList<InterestRateTier>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InterestRateTier> tiers = await _tiers.GetAllAsync(cancellationToken);
        return tiers.OrderBy(t => t.AccountType).ThenBy(t => t.MinBalance).ToList();
    }

    public async Task<Result<InterestRateTier>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InterestRateTier? tier = await _tiers.GetByIdAsync(id, cancellationToken);
        if (tier is null)
        {
            return Result<InterestRateTier>.Failure("Interest rate tier not found.");
        }

        return Result<InterestRateTier>.Success(tier);
    }

    public async Task<Result<InterestRateTier>> CreateAsync(InterestRateTier tier, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(tier, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<InterestRateTier>.Failure(validation.Error!);
        }

        await _tiers.AddAsync(tier, cancellationToken);
        return Result<InterestRateTier>.Success(tier);
    }

    public async Task<Result<InterestRateTier>> UpdateAsync(InterestRateTier tier, CancellationToken cancellationToken = default)
    {
        InterestRateTier? existing = await _tiers.GetByIdAsync(tier.Id, cancellationToken);
        if (existing is null)
        {
            return Result<InterestRateTier>.Failure("Interest rate tier not found.");
        }

        Result validation = await ValidateAsync(tier, tier.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<InterestRateTier>.Failure(validation.Error!);
        }

        await _tiers.UpdateAsync(tier, cancellationToken);
        return Result<InterestRateTier>.Success(tier);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InterestRateTier? tier = await _tiers.GetByIdAsync(id, cancellationToken);
        if (tier is null)
        {
            return Result.Failure("Interest rate tier not found.");
        }

        await _tiers.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _tiers.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<InterestRateTier>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<InterestRateTier> tiers = await _tiers.FindAsync(
            t => t.AccountType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                || t.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return tiers.OrderBy(t => t.AccountType).ThenBy(t => t.MinBalance).ToList();
    }

    private async Task<Result> ValidateAsync(InterestRateTier tier, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (tier.MaxBalance.HasValue && tier.MinBalance >= tier.MaxBalance.Value)
        {
            return Result.Failure("Minimum balance must be less than maximum balance.");
        }

        if (tier.Rate < 0)
        {
            return Result.Failure("Rate cannot be negative.");
        }

        if (tier.IsActive)
        {
            IReadOnlyList<InterestRateTier> others = await _tiers.FindAsync(
                t => t.Id != excludeId && t.AccountType == tier.AccountType && t.IsActive, cancellationToken);
            bool overlaps = others.Any(o =>
                tier.MinBalance < (o.MaxBalance ?? decimal.MaxValue)
                && (!tier.MaxBalance.HasValue || tier.MaxBalance.Value > o.MinBalance));
            if (overlaps)
            {
                return Result.Failure("This balance range overlaps an existing active tier for this account type.");
            }
        }

        return Result.Success();
    }
}
