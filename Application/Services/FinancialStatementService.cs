using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class FinancialStatementService : IFinancialStatementService
{
    private readonly IRepository<FinancialStatement> _statements;
    private readonly IRepository<Fee> _fees;
    private readonly IRepository<InterestAccrual> _accruals;
    private readonly IRepository<Payroll> _payrolls;

    public FinancialStatementService(IRepository<FinancialStatement> statements, IRepository<Fee> fees, IRepository<InterestAccrual> accruals, IRepository<Payroll> payrolls)
    {
        _statements = statements;
        _fees = fees;
        _accruals = accruals;
        _payrolls = payrolls;
    }

    public async Task<IReadOnlyList<FinancialStatement>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FinancialStatement> statements = await _statements.GetAllAsync(cancellationToken);
        return statements.OrderByDescending(s => s.CreatedAt).ToList();
    }

    public async Task<Result<FinancialStatement>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FinancialStatement? statement = await _statements.GetByIdAsync(id, cancellationToken);
        if (statement is null)
        {
            return Result<FinancialStatement>.Failure("Financial statement not found.");
        }

        return Result<FinancialStatement>.Success(statement);
    }

    public async Task<Result<FinancialStatement>> CreateAsync(FinancialStatement statement, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(statement.Period))
        {
            return Result<FinancialStatement>.Failure("Period is required.");
        }

        statement.NetResult = statement.TotalIncome - statement.TotalExpenses;
        if (statement.GeneratedDate == default)
        {
            statement.GeneratedDate = DateTime.UtcNow;
        }

        await _statements.AddAsync(statement, cancellationToken);
        return Result<FinancialStatement>.Success(statement);
    }

    public async Task<Result<FinancialStatement>> GenerateMonthlyAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        if (year < 2000 || year > 2100)
        {
            return Result<FinancialStatement>.Failure("Year must be between 2000 and 2100.");
        }

        if (month < 1 || month > 12)
        {
            return Result<FinancialStatement>.Failure("Month must be between 1 and 12.");
        }

        string period = $"{year}-{month:D2}";
        IReadOnlyList<FinancialStatement> existing = await _statements.FindAsync(
            s => s.Period == period && s.StatementType == FinancialStatementType.IncomeStatement, cancellationToken);
        if (existing.Count > 0)
        {
            return Result<FinancialStatement>.Failure("An income statement already exists for this period.");
        }

        IReadOnlyList<Fee> fees = await _fees.FindAsync(
            f => f.FeeDate.Year == year && f.FeeDate.Month == month, cancellationToken);
        decimal feesTotal = fees.Sum(f => f.Amount);
        IReadOnlyList<InterestAccrual> accruals = await _accruals.FindAsync(
            a => a.PostedAt.Year == year && a.PostedAt.Month == month, cancellationToken);
        decimal interestTotal = accruals.Sum(a => a.Amount);
        decimal totalIncome = feesTotal + interestTotal;
        IReadOnlyList<Payroll> payrolls = await _payrolls.FindAsync(p => p.Month == period, cancellationToken);
        decimal totalExpenses = payrolls.Sum(p => p.NetSalary);
        FinancialStatement statement = new()
        {
            StatementType = FinancialStatementType.IncomeStatement,
            Period = period,
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            NetResult = totalIncome - totalExpenses,
            GeneratedDate = DateTime.UtcNow,
            Status = FinancialStatementStatus.Draft
        };
        await _statements.AddAsync(statement, cancellationToken);
        return Result<FinancialStatement>.Success(statement);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FinancialStatement? statement = await _statements.GetByIdAsync(id, cancellationToken);
        if (statement is null)
        {
            return Result.Failure("Financial statement not found.");
        }

        await _statements.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _statements.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
