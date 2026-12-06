using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class TermDepositRateTierService : ITermDepositRateTierService
{
    private readonly IRepository<TermDepositRateTier> _tiers;

    public TermDepositRateTierService(IRepository<TermDepositRateTier> tiers)
    {
        _tiers = tiers;
    }

    public async Task<IReadOnlyList<TermDepositRateTier>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TermDepositRateTier> items = await _tiers.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<TermDepositRateTier>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TermDepositRateTier? entity = await _tiers.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<TermDepositRateTier>.Failure("Rate tier not found.");
        }

        return Result<TermDepositRateTier>.Success(entity);
    }

    public async Task<Result<TermDepositRateTier>> CreateAsync(TermDepositRateTier entity, CancellationToken cancellationToken = default)
    {
        if (entity.MinAmount <= 0)
        {
            return Result<TermDepositRateTier>.Failure("Minimum amount must be greater than zero.");
        }

        if (entity.MaxAmount.HasValue && entity.MaxAmount.Value <= entity.MinAmount)
        {
            return Result<TermDepositRateTier>.Failure("Maximum amount must be greater than minimum amount.");
        }

        if (entity.MaxTermMonths.HasValue && entity.MaxTermMonths.Value < entity.MinTermMonths)
        {
            return Result<TermDepositRateTier>.Failure("Maximum term must not be less than minimum term.");
        }

        if (entity.InterestRate < 0)
        {
            return Result<TermDepositRateTier>.Failure("Interest rate cannot be negative.");
        }
        await _tiers.AddAsync(entity, cancellationToken);
        return Result<TermDepositRateTier>.Success(entity);
    }

    public async Task<Result<TermDepositRateTier>> UpdateAsync(TermDepositRateTier entity, CancellationToken cancellationToken = default)
    {
        TermDepositRateTier? existing = await _tiers.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<TermDepositRateTier>.Failure("Rate tier not found.");
        }

        await _tiers.UpdateAsync(entity, cancellationToken);
        return Result<TermDepositRateTier>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TermDepositRateTier? entity = await _tiers.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Rate tier not found.");
        }

        await _tiers.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _tiers.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<decimal>> GetRateForAsync(decimal amount, int termMonths, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            return Result<decimal>.Failure("Amount must be greater than zero.");
        }

        if (termMonths <= 0)
        {
            return Result<decimal>.Failure("Term months must be greater than zero.");
        }

        IReadOnlyList<TermDepositRateTier> tiers = await _tiers.FindAsync(
            t => t.IsActive && amount >= t.MinAmount && (!t.MaxAmount.HasValue || amount <= t.MaxAmount.Value)
                && termMonths >= t.MinTermMonths && (!t.MaxTermMonths.HasValue || termMonths <= t.MaxTermMonths.Value), cancellationToken);
        if (tiers.Count == 0)
        {
            return Result<decimal>.Failure("No matching rate tier found.");
        }

        return Result<decimal>.Success(tiers.Max(t => t.InterestRate));
    }
}
