using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class LoanApplicationService : ILoanApplicationService
{
    private readonly IRepository<LoanApplication> _applications;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Loan> _loans;
    private readonly IRepository<LoanPayment> _payments;

    public LoanApplicationService(IRepository<LoanApplication> applications, IRepository<Customer> customers, IRepository<Account> accounts, IRepository<Loan> loans, IRepository<LoanPayment> payments)
    {
        _applications = applications;
        _customers = customers;
        _accounts = accounts;
        _loans = loans;
        _payments = payments;
    }

    public async Task<IReadOnlyList<LoanApplication>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanApplication> applications = await _applications.GetAllAsync(cancellationToken);
        return applications.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public async Task<Result<LoanApplication>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanApplication? application = await _applications.GetByIdAsync(id, cancellationToken);
        if (application is null)
        {
            return Result<LoanApplication>.Failure("Loan application not found.");
        }

        return Result<LoanApplication>.Success(application);
    }

    public async Task<Result<LoanApplication>> CreateAsync(LoanApplication application, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(application, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<LoanApplication>.Failure(validation.Error!);
        }

        if (application.AppliedDate == default)
        {
            application.AppliedDate = DateTime.UtcNow;
        }

        await _applications.AddAsync(application, cancellationToken);
        return Result<LoanApplication>.Success(application);
    }

    public async Task<Result<LoanApplication>> UpdateAsync(LoanApplication application, CancellationToken cancellationToken = default)
    {
        LoanApplication? existing = await _applications.GetByIdAsync(application.Id, cancellationToken);
        if (existing is null)
        {
            return Result<LoanApplication>.Failure("Loan application not found.");
        }

        Result validation = await ValidateAsync(application, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<LoanApplication>.Failure(validation.Error!);
        }

        await _applications.UpdateAsync(application, cancellationToken);
        return Result<LoanApplication>.Success(application);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanApplication? application = await _applications.GetByIdAsync(id, cancellationToken);
        if (application is null)
        {
            return Result.Failure("Loan application not found.");
        }

        await _applications.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _applications.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<LoanApplication>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<Customer> customers = await _customers.GetAllAsync(cancellationToken);
        HashSet<Guid> customerIds = customers
            .Where(c => c.FullName.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(c => c.Id)
            .ToHashSet();
        IReadOnlyList<LoanApplication> applications = await _applications.FindAsync(
            a => customerIds.Contains(a.CustomerId)
                || a.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return applications.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public async Task<Result<LoanApplication>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanApplication? application = await _applications.GetByIdAsync(id, cancellationToken);
        if (application is null)
        {
            return Result<LoanApplication>.Failure("Loan application not found.");
        }

        if (application.Status != LoanApplicationStatus.Submitted && application.Status != LoanApplicationStatus.UnderReview)
        {
            return Result<LoanApplication>.Failure("Only a submitted or under-review application can be approved.");
        }

        IReadOnlyList<Account> accounts = await _accounts.FindAsync(
            a => a.CustomerId == application.CustomerId && a.Status == AccountStatus.Active, cancellationToken);
        Account? account = accounts.OrderBy(a => a.CreatedAt).FirstOrDefault();
        if (account is null)
        {
            return Result<LoanApplication>.Failure("Customer has no active account.");
        }

        Loan loan = new()
        {
            CustomerId = application.CustomerId,
            AccountId = account.Id,
            BranchId = account.BranchId,
            LoanType = application.LoanType,
            Amount = application.RequestedAmount,
            InterestRate = application.InterestRate,
            TermMonths = application.TermMonths,
            Status = LoanStatus.Pending
        };
        try
        {
            loan.Approve();
        }
        catch (ValidationException ex)
        {
            return Result<LoanApplication>.Failure(ex.Message);
        }

        loan.Status = LoanStatus.Active;
        DateTime startDate = loan.StartDate!.Value;
        await _loans.AddAsync(loan, cancellationToken);
        for (int k = 1; k <= application.TermMonths; k++)
        {
            LoanPayment payment = new()
            {
                LoanId = loan.Id,
                DueDate = startDate.AddMonths(k),
                Amount = loan.MonthlyInstallment,
                PaidAmount = 0,
                Status = LoanPaymentStatus.Pending
            };
            await _payments.AddAsync(payment, cancellationToken);
        }

        application.Status = LoanApplicationStatus.Approved;
        application.DecisionDate = DateTime.Today;
        await _applications.UpdateAsync(application, cancellationToken);
        return Result<LoanApplication>.Success(application);
    }

    public async Task<Result<LoanApplication>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanApplication? application = await _applications.GetByIdAsync(id, cancellationToken);
        if (application is null)
        {
            return Result<LoanApplication>.Failure("Loan application not found.");
        }

        if (application.Status != LoanApplicationStatus.Submitted && application.Status != LoanApplicationStatus.UnderReview)
        {
            return Result<LoanApplication>.Failure("Only a submitted or under-review application can be rejected.");
        }

        application.Status = LoanApplicationStatus.Rejected;
        application.DecisionDate = DateTime.Today;
        await _applications.UpdateAsync(application, cancellationToken);
        return Result<LoanApplication>.Success(application);
    }

    private async Task<Result> ValidateAsync(LoanApplication application, CancellationToken cancellationToken)
    {
        if (application.RequestedAmount <= 0)
        {
            return Result.Failure("Requested amount must be greater than zero.");
        }

        if (application.TermMonths < 1 || application.TermMonths > 360)
        {
            return Result.Failure("Term months must be between 1 and 360.");
        }

        if (application.InterestRate < 0 || application.InterestRate > 100)
        {
            return Result.Failure("Interest rate must be between 0 and 100.");
        }

        if (application.MonthlyIncome <= 0)
        {
            return Result.Failure("Monthly income must be greater than zero.");
        }

        Customer? customer = await _customers.GetByIdAsync(application.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        return Result.Success();
    }
}
