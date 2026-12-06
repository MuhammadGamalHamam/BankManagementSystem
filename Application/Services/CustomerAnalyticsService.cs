using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class CustomerAnalyticsService : ICustomerAnalyticsService
{
    private readonly IRepository<CustomerAnalytics> _analytics;
    private readonly IRepository<Customer> _customers;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Transaction> _transactions;
    private readonly IRepository<Fee> _fees;

    public CustomerAnalyticsService(IRepository<CustomerAnalytics> analytics, IRepository<Customer> customers, IAccountRepository accounts, IRepository<Transaction> transactions, IRepository<Fee> fees)
    {
        _analytics = analytics;
        _customers = customers;
        _accounts = accounts;
        _transactions = transactions;
        _fees = fees;
    }

    public async Task<IReadOnlyList<CustomerAnalytics>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerAnalytics> analytics = await _analytics.GetAllAsync(cancellationToken);
        return analytics.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public async Task<Result<CustomerAnalytics>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerAnalytics? analytics = await _analytics.GetByIdAsync(id, cancellationToken);
        if (analytics is null)
        {
            return Result<CustomerAnalytics>.Failure("Customer analytics not found.");
        }

        return Result<CustomerAnalytics>.Success(analytics);
    }

    public async Task<Result<CustomerAnalytics>> CreateAsync(CustomerAnalytics analytics, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(analytics.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<CustomerAnalytics>.Failure("Customer not found.");
        }

        if (analytics.CalculatedDate == default)
        {
            analytics.CalculatedDate = DateTime.Today;
        }

        await _analytics.AddAsync(analytics, cancellationToken);
        return Result<CustomerAnalytics>.Success(analytics);
    }

    public async Task<Result<CustomerAnalytics>> CalculateAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Result<CustomerAnalytics>.Failure("Customer not found.");
        }

        IReadOnlyList<Account> accounts = await _accounts.FindAsync(a => a.CustomerId == customerId, cancellationToken);
        HashSet<Guid> accountIds = accounts.Select(a => a.Id).ToHashSet();
        IReadOnlyList<Transaction> transactions = await _transactions.FindAsync(t => accountIds.Contains(t.AccountId), cancellationToken);
        IReadOnlyList<Fee> fees = await _fees.FindAsync(f => accountIds.Contains(f.AccountId), cancellationToken);
        int totalTransactions = transactions.Count;
        decimal totalVolume = transactions.Sum(t => t.Amount.Amount);
        decimal feesTotal = fees.Sum(f => f.Amount);
        decimal totalBalance = accounts.Sum(a => a.Balance.Amount);
        int activityScore = Math.Min(100, totalTransactions);
        int profitabilityScore = Math.Clamp((int)(feesTotal + totalBalance / 1000m), 0, 100);
        DateTime? lastTransactionDate = transactions.Count == 0 ? null : transactions.Max(t => t.TransactionDate);
        int inactivityDays = lastTransactionDate is null ? 365 : (DateTime.Today - lastTransactionDate.Value.Date).Days;
        int churnRisk = inactivityDays < 30 ? 0 : inactivityDays < 90 ? 1 : 2;
        IReadOnlyList<CustomerAnalytics> existing = await _analytics.FindAsync(a => a.CustomerId == customerId, cancellationToken);
        CustomerAnalytics? analytics = existing.FirstOrDefault();
        if (analytics is not null)
        {
            analytics.ActivityScore = activityScore;
            analytics.ProfitabilityScore = profitabilityScore;
            analytics.ChurnRisk = churnRisk;
            analytics.TotalTransactions = totalTransactions;
            analytics.TotalVolume = totalVolume;
            analytics.CalculatedDate = DateTime.Today;
            await _analytics.UpdateAsync(analytics, cancellationToken);
            return Result<CustomerAnalytics>.Success(analytics);
        }

        CustomerAnalytics created = new()
        {
            CustomerId = customerId,
            ActivityScore = activityScore,
            ProfitabilityScore = profitabilityScore,
            ChurnRisk = churnRisk,
            TotalTransactions = totalTransactions,
            TotalVolume = totalVolume,
            CalculatedDate = DateTime.Today
        };
        await _analytics.AddAsync(created, cancellationToken);
        return Result<CustomerAnalytics>.Success(created);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerAnalytics? analytics = await _analytics.GetByIdAsync(id, cancellationToken);
        if (analytics is null)
        {
            return Result.Failure("Customer analytics not found.");
        }

        await _analytics.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _analytics.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
