using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class TaxDeductionService : ITaxDeductionService
{
    private readonly IRepository<TaxDeduction> _taxDeductions;
    private readonly IRepository<Account> _accounts;

    public TaxDeductionService(IRepository<TaxDeduction> taxDeductions, IRepository<Account> accounts)
    {
        _taxDeductions = taxDeductions;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<TaxDeduction>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TaxDeduction> taxDeductions = await _taxDeductions.GetAllAsync(cancellationToken);
        return taxDeductions.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public async Task<Result<TaxDeduction>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TaxDeduction? taxDeduction = await _taxDeductions.GetByIdAsync(id, cancellationToken);
        if (taxDeduction is null)
        {
            return Result<TaxDeduction>.Failure("Tax deduction not found.");
        }

        return Result<TaxDeduction>.Success(taxDeduction);
    }

    public async Task<Result<TaxDeduction>> CreateAsync(TaxDeduction taxDeduction, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(taxDeduction, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<TaxDeduction>.Failure(validation.Error!);
        }

        taxDeduction.TaxAmount = taxDeduction.InterestAmount * taxDeduction.TaxRate / 100;
        await _taxDeductions.AddAsync(taxDeduction, cancellationToken);
        return Result<TaxDeduction>.Success(taxDeduction);
    }

    public async Task<Result<TaxDeduction>> UpdateAsync(TaxDeduction taxDeduction, CancellationToken cancellationToken = default)
    {
        TaxDeduction? existing = await _taxDeductions.GetByIdAsync(taxDeduction.Id, cancellationToken);
        if (existing is null)
        {
            return Result<TaxDeduction>.Failure("Tax deduction not found.");
        }

        Result validation = await ValidateAsync(taxDeduction, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<TaxDeduction>.Failure(validation.Error!);
        }

        taxDeduction.TaxAmount = taxDeduction.InterestAmount * taxDeduction.TaxRate / 100;
        await _taxDeductions.UpdateAsync(taxDeduction, cancellationToken);
        return Result<TaxDeduction>.Success(taxDeduction);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TaxDeduction? taxDeduction = await _taxDeductions.GetByIdAsync(id, cancellationToken);
        if (taxDeduction is null)
        {
            return Result.Failure("Tax deduction not found.");
        }

        await _taxDeductions.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _taxDeductions.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<TaxDeduction>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        HashSet<Guid> matchingAccountIds = accounts
            .Where(a => a.AccountNumber.Value.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Id)
            .ToHashSet();
        IReadOnlyList<TaxDeduction> taxDeductions = await _taxDeductions.FindAsync(
            t => t.TaxYear.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                || matchingAccountIds.Contains(t.AccountId)
                || t.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return taxDeductions.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public async Task<Result<TaxDeduction>> RefundAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TaxDeduction? taxDeduction = await _taxDeductions.GetByIdAsync(id, cancellationToken);
        if (taxDeduction is null)
        {
            return Result<TaxDeduction>.Failure("Tax deduction not found.");
        }

        if (taxDeduction.Status != TaxDeductionStatus.Deducted)
        {
            return Result<TaxDeduction>.Failure("Only a deducted tax can be refunded.");
        }

        taxDeduction.Status = TaxDeductionStatus.Refunded;
        await _taxDeductions.UpdateAsync(taxDeduction, cancellationToken);
        return Result<TaxDeduction>.Success(taxDeduction);
    }

    private async Task<Result> ValidateAsync(TaxDeduction taxDeduction, CancellationToken cancellationToken)
    {
        if (taxDeduction.TaxRate < 0 || taxDeduction.TaxRate > 100)
        {
            return Result.Failure("Tax rate must be between 0 and 100.");
        }

        if (taxDeduction.TaxYear < 2000 || taxDeduction.TaxYear > 2100)
        {
            return Result.Failure("Tax year must be between 2000 and 2100.");
        }

        if (taxDeduction.InterestAmount < 0)
        {
            return Result.Failure("Interest amount cannot be negative.");
        }

        Account? account = await _accounts.GetByIdAsync(taxDeduction.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        return Result.Success();
    }
}
