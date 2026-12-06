using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class LiquidityForecastService : ILiquidityForecastService
{
    private readonly IRepository<LiquidityForecast> _forecasts;
    private readonly IRepository<Branch> _branches;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<ScheduledPayment> _scheduledPayments;
    private readonly IRepository<LoanPayment> _loanPayments;
    private readonly IRepository<Loan> _loans;
    private readonly IRepository<DirectDebit> _directDebits;
    private readonly IRepository<Payroll> _payrolls;
    private readonly IRepository<Employee> _employees;

    public LiquidityForecastService(IRepository<LiquidityForecast> forecasts, IRepository<Branch> branches, IAccountRepository accounts, IRepository<ScheduledPayment> scheduledPayments, IRepository<LoanPayment> loanPayments, IRepository<Loan> loans, IRepository<DirectDebit> directDebits, IRepository<Payroll> payrolls, IRepository<Employee> employees)
    {
        _forecasts = forecasts;
        _branches = branches;
        _accounts = accounts;
        _scheduledPayments = scheduledPayments;
        _loanPayments = loanPayments;
        _loans = loans;
        _directDebits = directDebits;
        _payrolls = payrolls;
        _employees = employees;
    }

    public async Task<IReadOnlyList<LiquidityForecast>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LiquidityForecast> forecasts = await _forecasts.GetAllAsync(cancellationToken);
        return forecasts.OrderByDescending(f => f.ForecastDate).ToList();
    }

    public async Task<Result<LiquidityForecast>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LiquidityForecast? forecast = await _forecasts.GetByIdAsync(id, cancellationToken);
        if (forecast is null)
        {
            return Result<LiquidityForecast>.Failure("Liquidity forecast not found.");
        }

        return Result<LiquidityForecast>.Success(forecast);
    }

    public async Task<Result<LiquidityForecast>> CreateAsync(LiquidityForecast forecast, CancellationToken cancellationToken = default)
    {
        forecast.NetCash = forecast.ExpectedInflows - forecast.ExpectedOutflows;
        await _forecasts.AddAsync(forecast, cancellationToken);
        return Result<LiquidityForecast>.Success(forecast);
    }

    public async Task<IReadOnlyList<LiquidityForecast>> ForecastNextWeekAsync(CancellationToken cancellationToken = default)
    {
        DateTime from = DateTime.Today;
        DateTime to = DateTime.Today.AddDays(7);
        string payrollMonth = $"{DateTime.Today.Year}-{DateTime.Today.Month:D2}";
        IReadOnlyList<Branch> branches = await _branches.GetAllAsync(cancellationToken);
        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        Dictionary<Guid, Guid> accountBranches = accounts.ToDictionary(a => a.Id, a => a.BranchId);
        IReadOnlyList<ScheduledPayment> scheduled = await _scheduledPayments.FindAsync(
            p => p.Status == ScheduledPaymentStatus.Pending && p.PaymentDate.Date >= from && p.PaymentDate.Date <= to, cancellationToken);
        IReadOnlyList<LoanPayment> installments = await _loanPayments.FindAsync(
            p => p.Status == LoanPaymentStatus.Pending && p.DueDate.Date >= from && p.DueDate.Date <= to, cancellationToken);
        IReadOnlyList<Loan> loans = await _loans.GetAllAsync(cancellationToken);
        Dictionary<Guid, Guid> loanBranches = loans.ToDictionary(l => l.Id, l => l.BranchId);
        IReadOnlyList<DirectDebit> debits = await _directDebits.FindAsync(
            d => d.Status == DirectDebitStatus.Active && d.NextDebitDate.Date >= from && d.NextDebitDate.Date <= to, cancellationToken);
        IReadOnlyList<Payroll> payrolls = await _payrolls.FindAsync(p => p.Month == payrollMonth && !p.IsPaid, cancellationToken);
        IReadOnlyList<Employee> employees = await _employees.GetAllAsync(cancellationToken);
        Dictionary<Guid, Guid> employeeBranches = employees.ToDictionary(e => e.Id, e => e.BranchId);
        List<LiquidityForecast> created = new();
        foreach (Branch branch in branches)
        {
            decimal scheduledTotal = scheduled
                .Where(p => accountBranches.TryGetValue(p.AccountId, out Guid branchId) && branchId == branch.Id)
                .Sum(p => p.Amount);
            decimal installmentsTotal = installments
                .Where(p => loanBranches.TryGetValue(p.LoanId, out Guid branchId) && branchId == branch.Id)
                .Sum(p => p.Amount);
            decimal inflows = scheduledTotal + installmentsTotal;
            decimal debitsTotal = debits
                .Where(d => accountBranches.TryGetValue(d.AccountId, out Guid branchId) && branchId == branch.Id)
                .Sum(d => d.Amount.Amount);
            decimal payrollTotal = payrolls
                .Where(p => employeeBranches.TryGetValue(p.EmployeeId, out Guid branchId) && branchId == branch.Id)
                .Sum(p => p.NetSalary);
            decimal outflows = debitsTotal + payrollTotal;
            LiquidityForecast forecast = new()
            {
                BranchId = branch.Id,
                ForecastDate = to,
                ExpectedInflows = inflows,
                ExpectedOutflows = outflows,
                NetCash = inflows - outflows,
                Status = LiquidityForecastStatus.Draft
            };
            await _forecasts.AddAsync(forecast, cancellationToken);
            created.Add(forecast);
        }

        return created;
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LiquidityForecast? forecast = await _forecasts.GetByIdAsync(id, cancellationToken);
        if (forecast is null)
        {
            return Result.Failure("Liquidity forecast not found.");
        }

        await _forecasts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _forecasts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
