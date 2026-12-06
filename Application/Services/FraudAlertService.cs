using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class FraudAlertService : IFraudAlertService
{
    private readonly IRepository<FraudAlert> _alerts;
    private readonly IRepository<Account> _accounts;

    public FraudAlertService(IRepository<FraudAlert> alerts, IRepository<Account> accounts)
    {
        _alerts = alerts;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<FraudAlert>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FraudAlert> alerts = await _alerts.GetAllAsync(cancellationToken);
        return alerts.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public async Task<Result<FraudAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FraudAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<FraudAlert>.Failure("Fraud alert not found.");
        }

        return Result<FraudAlert>.Success(alert);
    }

    public async Task<Result<FraudAlert>> CreateAsync(FraudAlert alert, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(alert, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<FraudAlert>.Failure(validation.Error!);
        }

        await _alerts.AddAsync(alert, cancellationToken);
        return Result<FraudAlert>.Success(alert);
    }

    public async Task<Result<FraudAlert>> UpdateAsync(FraudAlert alert, CancellationToken cancellationToken = default)
    {
        FraudAlert? existing = await _alerts.GetByIdAsync(alert.Id, cancellationToken);
        if (existing is null)
        {
            return Result<FraudAlert>.Failure("Fraud alert not found.");
        }

        Result validation = await ValidateAsync(alert, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<FraudAlert>.Failure(validation.Error!);
        }

        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result<FraudAlert>.Success(alert);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FraudAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result.Failure("Fraud alert not found.");
        }

        await _alerts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _alerts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<FraudAlert>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<FraudAlert> alerts = await _alerts.FindAsync(
            a => a.Description.Contains(term, StringComparison.OrdinalIgnoreCase)
                || a.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return alerts.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public async Task<Result<FraudAlert>> InvestigateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FraudAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<FraudAlert>.Failure("Fraud alert not found.");
        }

        if (alert.Status != FraudAlertStatus.Open)
        {
            return Result<FraudAlert>.Failure("Only an open alert can be investigated.");
        }

        alert.Status = FraudAlertStatus.Investigating;
        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result<FraudAlert>.Success(alert);
    }

    public async Task<Result<FraudAlert>> ResolveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FraudAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<FraudAlert>.Failure("Fraud alert not found.");
        }

        if (alert.Status != FraudAlertStatus.Open && alert.Status != FraudAlertStatus.Investigating)
        {
            return Result<FraudAlert>.Failure("Only an open or investigating alert can be resolved.");
        }

        alert.Status = FraudAlertStatus.Resolved;
        alert.ResolvedDate = DateTime.UtcNow;
        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result<FraudAlert>.Success(alert);
    }

    public async Task<Result<FraudAlert>> DismissAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FraudAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<FraudAlert>.Failure("Fraud alert not found.");
        }

        if (alert.RiskScore >= 80)
        {
            return Result<FraudAlert>.Failure("High-risk alerts (score 80 or above) cannot be dismissed.");
        }

        if (alert.Status != FraudAlertStatus.Open && alert.Status != FraudAlertStatus.Investigating)
        {
            return Result<FraudAlert>.Failure("Only an open or investigating alert can be dismissed.");
        }

        alert.Status = FraudAlertStatus.Dismissed;
        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result<FraudAlert>.Success(alert);
    }

    private async Task<Result> ValidateAsync(FraudAlert alert, CancellationToken cancellationToken)
    {
        if (alert.RiskScore < 0 || alert.RiskScore > 100)
        {
            return Result.Failure("Risk score must be between 0 and 100.");
        }

        Account? account = await _accounts.GetByIdAsync(alert.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        if (string.IsNullOrWhiteSpace(alert.Description))
        {
            return Result.Failure("Description is required.");
        }

        return Result.Success();
    }
}
