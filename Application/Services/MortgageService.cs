using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class MortgageService : IMortgageService
{
    private readonly IRepository<Mortgage> _mortgages;
    private readonly IRepository<MortgagePayment> _payments;
    private readonly ICustomerRepository _customers;
    private readonly IAccountRepository _accounts;

    public MortgageService(IRepository<Mortgage> mortgages, IRepository<MortgagePayment> payments, ICustomerRepository customers, IAccountRepository accounts)
    {
        _mortgages = mortgages;
        _payments = payments;
        _customers = customers;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<Mortgage>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Mortgage> items = await _mortgages.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<Mortgage>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Mortgage? entity = await _mortgages.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<Mortgage>.Failure("Mortgage not found.");
        }

        return Result<Mortgage>.Success(entity);
    }

    public async Task<Result<Mortgage>> CreateAsync(Mortgage entity, CancellationToken cancellationToken = default)
    {
        if (entity.PropertyValue <= 0)
        {
            return Result<Mortgage>.Failure("Property value must be greater than zero.");
        }

        if (entity.LoanAmount <= 0)
        {
            return Result<Mortgage>.Failure("Loan amount must be greater than zero.");
        }

        if (entity.LoanAmount > entity.PropertyValue)
        {
            return Result<Mortgage>.Failure("Loan amount cannot exceed property value.");
        }

        if (entity.TermMonths <= 0)
        {
            return Result<Mortgage>.Failure("Term months must be greater than zero.");
        }

        if (entity.InterestRate < 0)
        {
            return Result<Mortgage>.Failure("Interest rate cannot be negative.");
        }

        Customer? customer = await _customers.GetByIdAsync(entity.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<Mortgage>.Failure("Customer not found.");
        }

        if (entity.AccountId.HasValue)
        {
            Account? account = await _accounts.GetByIdAsync(entity.AccountId.Value, cancellationToken);
            if (account is null)
            {
                return Result<Mortgage>.Failure("Account not found.");
            }
        }

        entity.Status = MortgageStatus.Active;
        entity.MonthlyPayment = Math.Round(entity.LoanAmount * (1 + entity.InterestRate * entity.TermMonths / 12 / 100) / entity.TermMonths, 2, MidpointRounding.AwayFromZero);
        await _mortgages.AddAsync(entity, cancellationToken);
        return Result<Mortgage>.Success(entity);
    }

    public async Task<Result<Mortgage>> UpdateAsync(Mortgage entity, CancellationToken cancellationToken = default)
    {
        Mortgage? existing = await _mortgages.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Mortgage>.Failure("Mortgage not found.");
        }

        await _mortgages.UpdateAsync(entity, cancellationToken);
        return Result<Mortgage>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Mortgage? entity = await _mortgages.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Mortgage not found.");
        }

        await _mortgages.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _mortgages.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<Mortgage>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Mortgage? mortgage = await _mortgages.GetByIdAsync(id, cancellationToken);
        if (mortgage is null)
        {
            return Result<Mortgage>.Failure("Mortgage not found.");
        }

        if (mortgage.Status != MortgageStatus.Active)
        {
            return Result<Mortgage>.Failure("Only an active mortgage can be approved.");
        }

        IReadOnlyList<MortgagePayment> existing = await _payments.FindAsync(p => p.MortgageId == id, cancellationToken);
        if (existing.Count > 0)
        {
            return Result<Mortgage>.Failure("Mortgage payments already scheduled.");
        }

        mortgage.StartDate = DateTime.Today;
        mortgage.EndDate = mortgage.StartDate.AddMonths(mortgage.TermMonths);
        mortgage.MonthlyPayment = Math.Round(mortgage.LoanAmount * (1 + mortgage.InterestRate * mortgage.TermMonths / 12 / 100) / mortgage.TermMonths, 2, MidpointRounding.AwayFromZero);
        await _mortgages.UpdateAsync(mortgage, cancellationToken);
        for (int month = 1; month <= mortgage.TermMonths; month++)
        {
            MortgagePayment payment = new()
            {
                MortgageId = mortgage.Id,
                DueDate = mortgage.StartDate.AddMonths(month),
                Amount = mortgage.MonthlyPayment,
                PaidAmount = 0,
                Status = MortgagePaymentStatus.Pending
            };
            await _payments.AddAsync(payment, cancellationToken);
        }

        return Result<Mortgage>.Success(mortgage);
    }

    public async Task<Result<Mortgage>> ApplyPaymentAsync(Guid id, decimal amount, CancellationToken cancellationToken = default)
    {
        Mortgage? mortgage = await _mortgages.GetByIdAsync(id, cancellationToken);
        if (mortgage is null)
        {
            return Result<Mortgage>.Failure("Mortgage not found.");
        }

        try
        {
            mortgage.ApplyPayment(amount);
        }
        catch (ValidationException ex)
        {
            return Result<Mortgage>.Failure(ex.Message);
        }

        await _mortgages.UpdateAsync(mortgage, cancellationToken);
        IReadOnlyList<MortgagePayment> pending = await _payments.FindAsync(
            p => p.MortgageId == id && p.Status == MortgagePaymentStatus.Pending, cancellationToken);
        if (pending.Count > 0)
        {
            MortgagePayment payment = pending.OrderBy(p => p.DueDate).First();
            payment.PaidAmount += amount;
            if (payment.PaidAmount >= payment.Amount)
            {
                payment.Status = MortgagePaymentStatus.Paid;
                payment.PaidDate = DateTime.Today;
            }

            await _payments.UpdateAsync(payment, cancellationToken);
        }

        return Result<Mortgage>.Success(mortgage);
    }
    public async Task<IReadOnlyList<MortgagePayment>> ListPaymentsAsync(Guid mortgageId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MortgagePayment> payments = await _payments.FindAsync(p => p.MortgageId == mortgageId, cancellationToken);
        return payments.OrderBy(p => p.DueDate).ToList();
    }

}
