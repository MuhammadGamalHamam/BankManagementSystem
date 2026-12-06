using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class InterestService : IInterestService
{
    private readonly IRepository<InterestAccrual> _accruals;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Transaction> _transactions;

    public InterestService(IRepository<InterestAccrual> accruals, IAccountRepository accounts, IRepository<Transaction> transactions)
    {
        _accruals = accruals;
        _accounts = accounts;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<InterestAccrual>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InterestAccrual> accruals = await _accruals.GetAllAsync(cancellationToken);
        return accruals.OrderByDescending(a => a.PostedAt).ToList();
    }

    public async Task<IReadOnlyList<InterestAccrual>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InterestAccrual> accruals = await _accruals.FindAsync(a => a.AccountId == accountId, cancellationToken);
        return accruals.OrderByDescending(a => a.PostedAt).ToList();
    }

    public async Task<int> AccrueMonthlyAsync(string period, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Account> accounts = await _accounts.FindAsync(
            a => a.Status == AccountStatus.Active && a.AccountType == AccountType.Savings, cancellationToken);
        int created = 0;
        foreach (Account account in accounts)
        {
            IReadOnlyList<InterestAccrual> existing = await _accruals.FindAsync(
                a => a.AccountId == account.Id && a.Period == period, cancellationToken);
            if (existing.Count > 0)
            {
                continue;
            }

            decimal amount = account.Balance.Amount * account.InterestRate / 12 / 100;
            if (amount <= 0)
            {
                continue;
            }

            Transaction transaction = account.Deposit(new Money(amount, account.Currency), TransactionType.Interest);
            InterestAccrual accrual = new()
            {
                AccountId = account.Id,
                Period = period,
                Rate = account.InterestRate,
                Amount = amount,
                PostedAt = DateTime.UtcNow,
                AccrualFrequency = AccrualFrequency.Monthly,
                CompoundedAmount = account.Balance.Amount
            };
            await _accruals.AddAsync(accrual, cancellationToken);
            transaction.Reference = "INT-" + period;
            transaction.Description = "Monthly interest for " + period;
            await _transactions.AddAsync(transaction, cancellationToken);
            AppEvents.RaiseTransactionPosted(transaction);
            await _accounts.UpdateAsync(account, cancellationToken);
            created++;
        }

        return created;
    }

    public async Task<int> PostDailyInterestAsync(CancellationToken cancellationToken = default)
    {
        return await AccrueDailyAsync(cancellationToken);
    }

    public async Task<int> AccrueDailyAsync(CancellationToken cancellationToken = default)
    {
        string period = DateTime.Today.ToString("yyyy-MM-dd");
        IReadOnlyList<Account> accounts = await _accounts.FindAsync(
            a => a.Status == AccountStatus.Active && a.AccountType == AccountType.Savings, cancellationToken);
        int created = 0;
        foreach (Account account in accounts)
        {
            IReadOnlyList<InterestAccrual> existing = await _accruals.FindAsync(
                a => a.AccountId == account.Id && a.Period == period, cancellationToken);
            if (existing.Count > 0)
            {
                continue;
            }

            decimal amount = account.Balance.Amount * account.InterestRate / 365 / 100;
            if (amount <= 0)
            {
                continue;
            }

            Transaction transaction = account.Deposit(new Money(amount, account.Currency), TransactionType.Interest);
            InterestAccrual accrual = new()
            {
                AccountId = account.Id,
                Period = period,
                Rate = account.InterestRate,
                Amount = amount,
                PostedAt = DateTime.UtcNow,
                AccrualFrequency = AccrualFrequency.Daily,
                CompoundedAmount = account.Balance.Amount
            };
            await _accruals.AddAsync(accrual, cancellationToken);
            transaction.Reference = "INT-DAILY-" + period;
            transaction.Description = "Daily interest for " + period;
            await _transactions.AddAsync(transaction, cancellationToken);
            AppEvents.RaiseTransactionPosted(transaction);
            await _accounts.UpdateAsync(account, cancellationToken);
            created++;
        }

        return created;
    }

    public async Task<decimal> TotalInterestAsync(string period, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InterestAccrual> accruals = await _accruals.FindAsync(a => a.Period == period, cancellationToken);
        return accruals.Sum(a => a.Amount);
    }
}
