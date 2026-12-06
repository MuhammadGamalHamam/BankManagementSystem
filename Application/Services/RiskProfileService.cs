using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class RiskProfileService : IRiskProfileService
{
    private readonly IRepository<RiskProfile> _profiles;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Transaction> _transactions;

    public RiskProfileService(IRepository<RiskProfile> profiles, IAccountRepository accounts, IRepository<Transaction> transactions)
    {
        _profiles = profiles;
        _accounts = accounts;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<RiskProfile>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<RiskProfile> profiles = await _profiles.GetAllAsync(cancellationToken);
        return profiles.OrderByDescending(p => p.ReviewDate).ToList();
    }

    public async Task<Result<RiskProfile>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        RiskProfile? profile = await _profiles.GetByIdAsync(id, cancellationToken);
        if (profile is null)
        {
            return Result<RiskProfile>.Failure("Risk profile not found.");
        }

        return Result<RiskProfile>.Success(profile);
    }

    public async Task<Result<RiskProfile>> CreateAsync(RiskProfile profile, CancellationToken cancellationToken = default)
    {
        if (profile.Score < 0 || profile.Score > 100)
        {
            return Result<RiskProfile>.Failure("Score must be between 0 and 100.");
        }

        await _profiles.AddAsync(profile, cancellationToken);
        return Result<RiskProfile>.Success(profile);
    }

    public async Task<Result<RiskProfile>> UpdateAsync(RiskProfile profile, CancellationToken cancellationToken = default)
    {
        if (profile.Score < 0 || profile.Score > 100)
        {
            return Result<RiskProfile>.Failure("Score must be between 0 and 100.");
        }

        profile.UpdatedAt = DateTime.UtcNow;
        await _profiles.UpdateAsync(profile, cancellationToken);
        return Result<RiskProfile>.Success(profile);
    }

    public async Task<Result<RiskProfile>> AssessAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Account> accounts = await _accounts.FindAsync(a => a.CustomerId == customerId, cancellationToken);
        decimal totalBalance = accounts.Sum(a => a.Balance.Amount);
        HashSet<Guid> accountIds = accounts.Select(a => a.Id).ToHashSet();
        IReadOnlyList<Transaction> transactions = await _transactions.FindAsync(t => accountIds.Contains(t.AccountId), cancellationToken);
        int transactionCount = transactions.Count;
        int score = 0;
        if (totalBalance >= 500000m)
        {
            score += 50;
        }
        else if (totalBalance >= 100000m)
        {
            score += 30;
        }
        else if (totalBalance >= 10000m)
        {
            score += 10;
        }

        if (transactionCount > 50)
        {
            score += 30;
        }
        else if (transactionCount > 20)
        {
            score += 15;
        }

        RiskLevel level = score >= 70 ? RiskLevel.High : score >= 40 ? RiskLevel.Medium : RiskLevel.Low;
        decimal withdrawalLimit = level switch
        {
            RiskLevel.Low => 5000m,
            RiskLevel.Medium => 20000m,
            _ => 5000m
        };
        decimal transferLimit = level switch
        {
            RiskLevel.Low => 10000m,
            RiskLevel.Medium => 50000m,
            _ => 10000m
        };
        IReadOnlyList<RiskProfile> existing = await _profiles.FindAsync(p => p.CustomerId == customerId, cancellationToken);
        RiskProfile? profile = existing.FirstOrDefault();
        if (profile is not null)
        {
            profile.Score = score;
            profile.RiskLevel = level;
            profile.DailyWithdrawalLimit = withdrawalLimit;
            profile.DailyTransferLimit = transferLimit;
            profile.ReviewDate = DateTime.Today;
            profile.UpdatedAt = DateTime.UtcNow;
            await _profiles.UpdateAsync(profile, cancellationToken);
            return Result<RiskProfile>.Success(profile);
        }

        RiskProfile created = new()
        {
            CustomerId = customerId,
            RiskLevel = level,
            DailyWithdrawalLimit = withdrawalLimit,
            DailyTransferLimit = transferLimit,
            Score = score,
            ReviewDate = DateTime.Today
        };
        await _profiles.AddAsync(created, cancellationToken);
        return Result<RiskProfile>.Success(created);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        RiskProfile? profile = await _profiles.GetByIdAsync(id, cancellationToken);
        if (profile is null)
        {
            return Result.Failure("Risk profile not found.");
        }

        await _profiles.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _profiles.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
