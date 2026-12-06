using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class LoanService : ILoanService
{
    private readonly IRepository<Loan> _loans;
    private readonly IRepository<LoanPayment> _payments;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<Branch> _branches;
    private readonly IAuditService? _auditService;

    public LoanService(IRepository<Loan> loans, IRepository<LoanPayment> payments, IRepository<Customer> customers, IRepository<Branch> branches, IAuditService? auditService = null)
    {
        _loans = loans;
        _payments = payments;
        _customers = customers;
        _branches = branches;
        _auditService = auditService;
    }

    public async Task<IReadOnlyList<Loan>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Loan> loans = await _loans.GetAllAsync(cancellationToken);
        return loans.OrderByDescending(l => l.Amount).ToList();
    }

    public async Task<Result<Loan>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Loan? loan = await _loans.GetByIdAsync(id, cancellationToken);
        if (loan is null)
        {
            return Result<Loan>.Failure("Loan not found.");
        }

        return Result<Loan>.Success(loan);
    }

    public async Task<IReadOnlyList<Loan>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Loan> loans = await _loans.FindAsync(l => l.CustomerId == customerId, cancellationToken);
        return loans.OrderByDescending(l => l.Amount).ToList();
    }

    public async Task<IReadOnlyList<LoanPayment>> ListOverdueAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanPayment> payments = await _payments.GetAllAsync(cancellationToken);
        IReadOnlyList<LoanPayment> overdue = payments
            .Where(p => p.Status == LoanPaymentStatus.Overdue || (p.Status == LoanPaymentStatus.Pending && p.DueDate.Date < DateTime.Today))
            .OrderBy(p => p.DueDate)
            .ToList();
        return overdue;
    }

    public async Task<Result<Loan>> ApplyAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        if (loan.Amount <= 0)
        {
            return Result<Loan>.Failure("Loan amount must be greater than zero.");
        }

        if (loan.TermMonths <= 0)
        {
            return Result<Loan>.Failure("Term months must be greater than zero.");
        }

        if (loan.InterestRate < 0)
        {
            return Result<Loan>.Failure("Interest rate cannot be negative.");
        }

        Customer? customer = await _customers.GetByIdAsync(loan.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<Loan>.Failure("Customer not found.");
        }

        Branch? branch = await _branches.GetByIdAsync(loan.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result<Loan>.Failure("Branch not found.");
        }

        loan.MonthlyInstallment = loan.Amount * (1 + loan.InterestRate * loan.TermMonths / 1200) / loan.TermMonths;
        loan.Status = LoanStatus.Pending;
        await _loans.AddAsync(loan, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Created", "Loan", loan.Id.ToString(), $"Loan application {loan.Amount} created.", cancellationToken);
        }

        return Result<Loan>.Success(loan);
    }

    public async Task<Result<Loan>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Loan? loan = await _loans.GetByIdAsync(id, cancellationToken);
        if (loan is null)
        {
            return Result<Loan>.Failure("Loan not found.");
        }

        if (loan.Status != LoanStatus.Pending)
        {
            return Result<Loan>.Failure("Only a pending loan can be approved.");
        }

        try
        {
            loan.Approve();
        }
        catch (ValidationException ex)
        {
            return Result<Loan>.Failure(ex.Message);
        }

        loan.Status = LoanStatus.Active;
        await _loans.UpdateAsync(loan, cancellationToken);
        for (int k = 1; k <= loan.TermMonths; k++)
        {
            LoanPayment payment = new()
            {
                LoanId = loan.Id,
                DueDate = loan.StartDate!.Value.AddMonths(k),
                Amount = loan.MonthlyInstallment,
                PaidAmount = 0,
                Status = LoanPaymentStatus.Pending
            };
            await _payments.AddAsync(payment, cancellationToken);
        }

        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Approved", "Loan", loan.Id.ToString(), $"Loan {loan.Amount} approved.", cancellationToken);
        }

        return Result<Loan>.Success(loan);
    }

    public async Task<Result<Loan>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Loan? loan = await _loans.GetByIdAsync(id, cancellationToken);
        if (loan is null)
        {
            return Result<Loan>.Failure("Loan not found.");
        }

        if (loan.Status != LoanStatus.Pending)
        {
            return Result<Loan>.Failure("Only a pending loan can be rejected.");
        }

        try
        {
            loan.Reject();
        }
        catch (ValidationException ex)
        {
            return Result<Loan>.Failure(ex.Message);
        }

        await _loans.UpdateAsync(loan, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Rejected", "Loan", loan.Id.ToString(), $"Loan {loan.Amount} rejected.", cancellationToken);
        }

        return Result<Loan>.Success(loan);
    }

    public async Task<Result<LoanPayment>> PayInstallmentAsync(Guid loanPaymentId, decimal amount, CancellationToken cancellationToken = default)
    {
        LoanPayment? payment = await _payments.GetByIdAsync(loanPaymentId, cancellationToken);
        if (payment is null)
        {
            return Result<LoanPayment>.Failure("Loan payment not found.");
        }

        if (amount <= 0)
        {
            return Result<LoanPayment>.Failure("Amount must be greater than zero.");
        }

        if (amount > payment.Amount - payment.PaidAmount)
        {
            return Result<LoanPayment>.Failure("Payment exceeds the remaining installment amount.");
        }

        payment.PaidAmount += amount;
        if (payment.PaidAmount >= payment.Amount)
        {
            payment.Status = LoanPaymentStatus.Paid;
            payment.PaidAt = DateTime.UtcNow;
        }

        await _payments.UpdateAsync(payment, cancellationToken);
        IReadOnlyList<LoanPayment> installments = await _payments.FindAsync(p => p.LoanId == payment.LoanId, cancellationToken);
        if (installments.Count > 0 && installments.All(p => p.Status == LoanPaymentStatus.Paid))
        {
            Loan? loan = await _loans.GetByIdAsync(payment.LoanId, cancellationToken);
            if (loan is not null && loan.Status != LoanStatus.Closed)
            {
                loan.Status = LoanStatus.Closed;
                await _loans.UpdateAsync(loan, cancellationToken);
            }
        }

        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Paid", "LoanPayment", payment.Id.ToString(), $"Loan installment payment {amount}.", cancellationToken);
        }

        return Result<LoanPayment>.Success(payment);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Loan? loan = await _loans.GetByIdAsync(id, cancellationToken);
        if (loan is null)
        {
            return Result.Failure("Loan not found.");
        }

        await _loans.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _loans.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
