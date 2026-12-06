using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class AmlService : IAmlService
{
    private const decimal DailyThreshold = 50000m;
    private const decimal HighRiskThreshold = 200000m;
    private readonly IRepository<AmlAlert> _alerts;
    private readonly IRepository<AmlReport> _reports;
    private readonly IRepository<Transaction> _transactions;
    private readonly IAccountRepository _accounts;

    public AmlService(IRepository<AmlAlert> alerts, IRepository<AmlReport> reports, IRepository<Transaction> transactions, IAccountRepository accounts)
    {
        _alerts = alerts;
        _reports = reports;
        _transactions = transactions;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<AmlAlert>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AmlAlert> alerts = await _alerts.GetAllAsync(cancellationToken);
        return alerts.OrderByDescending(a => a.DetectedDate).ToList();
    }

    public async Task<Result<AmlAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AmlAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<AmlAlert>.Failure("AML alert not found.");
        }

        return Result<AmlAlert>.Success(alert);
    }

    public async Task<Result<AmlAlert>> CreateAsync(AmlAlert alert, CancellationToken cancellationToken = default)
    {
        if (alert.Amount <= 0)
        {
            return Result<AmlAlert>.Failure("Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(alert.Reason))
        {
            return Result<AmlAlert>.Failure("Reason is required.");
        }

        await _alerts.AddAsync(alert, cancellationToken);
        return Result<AmlAlert>.Success(alert);
    }

    public async Task<Result<AmlAlert>> UpdateAsync(AmlAlert alert, CancellationToken cancellationToken = default)
    {
        if (alert.Amount <= 0)
        {
            return Result<AmlAlert>.Failure("Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(alert.Reason))
        {
            return Result<AmlAlert>.Failure("Reason is required.");
        }

        alert.UpdatedAt = DateTime.UtcNow;
        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result<AmlAlert>.Success(alert);
    }

    public async Task<int> ScanAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> transactions = await _transactions.GetAllAsync(cancellationToken);
        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        Dictionary<Guid, Guid> accountToCustomer = accounts.ToDictionary(a => a.Id, a => a.CustomerId);
        Dictionary<(Guid CustomerId, DateTime Day), decimal> dailyTotals = new();
        foreach (Transaction transaction in transactions)
        {
            if (!accountToCustomer.TryGetValue(transaction.AccountId, out Guid customerId))
            {
                continue;
            }

            (Guid CustomerId, DateTime Day) key = (customerId, transaction.TransactionDate.Date);
            dailyTotals[key] = dailyTotals.TryGetValue(key, out decimal total) ? total + transaction.Amount.Amount : transaction.Amount.Amount;
        }

        int created = 0;
        foreach (KeyValuePair<(Guid CustomerId, DateTime Day), decimal> entry in dailyTotals)
        {
            if (entry.Value <= DailyThreshold)
            {
                continue;
            }

            IReadOnlyList<AmlAlert> existing = await _alerts.FindAsync(a => a.CustomerId == entry.Key.CustomerId && a.DetectedDate.Date == entry.Key.Day, cancellationToken);
            if (existing.Count > 0)
            {
                continue;
            }

            AmlAlert alert = new()
            {
                CustomerId = entry.Key.CustomerId,
                AccountId = null,
                Amount = entry.Value,
                Reason = "Daily total exceeded the AML threshold.",
                RiskLevel = entry.Value > HighRiskThreshold ? RiskLevel.High : RiskLevel.Medium,
                Status = AmlAlertStatus.Open,
                DetectedDate = entry.Key.Day,
                ReviewedDate = null
            };
            await _alerts.AddAsync(alert, cancellationToken);
            created++;
        }

        return created;
    }

    public async Task<Result<AmlReport>> GenerateReportAsync(string period, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(period))
        {
            return Result<AmlReport>.Failure("Report period is required.");
        }

        IReadOnlyList<AmlAlert> alerts = await _alerts.FindAsync(a => a.DetectedDate.ToString("yyyy-MM") == period, cancellationToken);
        AmlReport report = new()
        {
            ReportPeriod = period,
            TotalAlerts = alerts.Count,
            ReportedAmount = alerts.Sum(a => a.Amount),
            GeneratedDate = DateTime.UtcNow,
            Status = 0
        };
        await _reports.AddAsync(report, cancellationToken);
        return Result<AmlReport>.Success(report);
    }

    public async Task<IReadOnlyList<AmlReport>> ListReportsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AmlReport> reports = await _reports.GetAllAsync(cancellationToken);
        return reports.OrderByDescending(r => r.GeneratedDate).ToList();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AmlAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result.Failure("AML alert not found.");
        }

        await _alerts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _alerts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
