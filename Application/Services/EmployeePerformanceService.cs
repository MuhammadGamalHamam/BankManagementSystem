using System.Globalization;
using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class EmployeePerformanceService : IEmployeePerformanceService
{
    private readonly IRepository<EmployeePerformanceReview> _reviews;
    private readonly IRepository<Employee> _employees;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Transaction> _transactions;
    private readonly IRepository<CustomerComplaint> _complaints;
    private readonly IRepository<SystemLog> _systemLogs;

    public EmployeePerformanceService(IRepository<EmployeePerformanceReview> reviews, IRepository<Employee> employees, IRepository<Account> accounts, IRepository<Transaction> transactions, IRepository<CustomerComplaint> complaints, IRepository<SystemLog> systemLogs)
    {
        _reviews = reviews;
        _employees = employees;
        _accounts = accounts;
        _transactions = transactions;
        _complaints = complaints;
        _systemLogs = systemLogs;
    }

    public async Task<IReadOnlyList<EmployeePerformanceReview>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<EmployeePerformanceReview> reviews = await _reviews.GetAllAsync(cancellationToken);
        return reviews.OrderByDescending(r => r.ReviewPeriod).ToList();
    }

    public async Task<Result<EmployeePerformanceReview>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EmployeePerformanceReview? review = await _reviews.GetByIdAsync(id, cancellationToken);
        if (review is null)
        {
            return Result<EmployeePerformanceReview>.Failure("Employee performance review not found.");
        }

        return Result<EmployeePerformanceReview>.Success(review);
    }

    public async Task<Result<EmployeePerformanceReview>> CreateAsync(EmployeePerformanceReview review, CancellationToken cancellationToken = default)
    {
        Employee? employee = await _employees.GetByIdAsync(review.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return Result<EmployeePerformanceReview>.Failure("Employee not found.");
        }

        if (string.IsNullOrWhiteSpace(review.ReviewPeriod))
        {
            return Result<EmployeePerformanceReview>.Failure("Review period is required.");
        }

        if (review.Score < 0 || review.Score > 100)
        {
            return Result<EmployeePerformanceReview>.Failure("Score must be between 0 and 100.");
        }

        IReadOnlyList<EmployeePerformanceReview> duplicates = await _reviews.FindAsync(r => r.EmployeeId == review.EmployeeId && r.ReviewPeriod == review.ReviewPeriod, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<EmployeePerformanceReview>.Failure("A review already exists for this employee and period.");
        }

        await _reviews.AddAsync(review, cancellationToken);
        return Result<EmployeePerformanceReview>.Success(review);
    }

    public async Task<Result<EmployeePerformanceReview>> UpdateAsync(EmployeePerformanceReview review, CancellationToken cancellationToken = default)
    {
        EmployeePerformanceReview? existing = await _reviews.GetByIdAsync(review.Id, cancellationToken);
        if (existing is null)
        {
            return Result<EmployeePerformanceReview>.Failure("Employee performance review not found.");
        }

        Employee? employee = await _employees.GetByIdAsync(review.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return Result<EmployeePerformanceReview>.Failure("Employee not found.");
        }

        if (string.IsNullOrWhiteSpace(review.ReviewPeriod))
        {
            return Result<EmployeePerformanceReview>.Failure("Review period is required.");
        }

        if (review.Score < 0 || review.Score > 100)
        {
            return Result<EmployeePerformanceReview>.Failure("Score must be between 0 and 100.");
        }

        IReadOnlyList<EmployeePerformanceReview> duplicates = await _reviews.FindAsync(r => r.EmployeeId == review.EmployeeId && r.ReviewPeriod == review.ReviewPeriod && r.Id != review.Id, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<EmployeePerformanceReview>.Failure("A review already exists for this employee and period.");
        }

        await _reviews.UpdateAsync(review, cancellationToken);
        return Result<EmployeePerformanceReview>.Success(review);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EmployeePerformanceReview? review = await _reviews.GetByIdAsync(id, cancellationToken);
        if (review is null)
        {
            return Result.Failure("Employee performance review not found.");
        }

        await _reviews.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _reviews.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<EmployeePerformanceReview>> EvaluateAsync(Guid employeeId, string period, CancellationToken cancellationToken = default)
    {
        Employee? employee = await _employees.GetByIdAsync(employeeId, cancellationToken);
        if (employee is null)
        {
            return Result<EmployeePerformanceReview>.Failure("Employee not found.");
        }

        bool parsed = DateTime.TryParseExact(period, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime monthStart);
        if (!parsed)
        {
            return Result<EmployeePerformanceReview>.Failure("Review period must be in yyyy-MM format.");
        }

        IReadOnlyList<EmployeePerformanceReview> duplicates = await _reviews.FindAsync(r => r.EmployeeId == employeeId && r.ReviewPeriod == period, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<EmployeePerformanceReview>.Failure("A review already exists for this employee and period.");
        }

        DateTime monthEnd = monthStart.AddMonths(1);
        IReadOnlyList<Account> branchAccounts = await _accounts.FindAsync(a => a.BranchId == employee.BranchId, cancellationToken);
        HashSet<Guid> accountIds = branchAccounts.Select(a => a.Id).ToHashSet();
        IReadOnlyList<Transaction> periodTransactions = await _transactions.FindAsync(t => accountIds.Contains(t.AccountId) && t.TransactionDate >= monthStart && t.TransactionDate < monthEnd, cancellationToken);
        int operationsCompleted = periodTransactions.Count;
        IReadOnlyList<CustomerComplaint> resolvedComplaints = await _complaints.FindAsync(c => c.Status == ComplaintStatus.Resolved && c.ResolvedAt.HasValue && c.ResolvedAt.Value >= monthStart && c.ResolvedAt.Value < monthEnd, cancellationToken);
        int complaintsResolved = resolvedComplaints.Count;
        IReadOnlyList<SystemLog> errorLogs = await _systemLogs.FindAsync(l => l.LogLevel == SystemLogLevel.Error && l.LoggedAt >= monthStart && l.LoggedAt < monthEnd, cancellationToken);
        int errorsCount = errorLogs.Count;
        int score = Math.Clamp(50 + operationsCompleted / 2 + complaintsResolved * 2 - errorsCount * 5, 0, 100);
        EmployeePerformanceReview review = new()
        {
            EmployeeId = employeeId,
            ReviewPeriod = period,
            OperationsCompleted = operationsCompleted,
            ComplaintsResolved = complaintsResolved,
            ErrorsCount = errorsCount,
            Score = score,
            ReviewerName = "System",
            ReviewDate = DateTime.Today
        };
        await _reviews.AddAsync(review, cancellationToken);
        return Result<EmployeePerformanceReview>.Success(review);
    }
}
