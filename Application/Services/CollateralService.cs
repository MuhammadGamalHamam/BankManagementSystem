using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class CollateralService : ICollateralService
{
    private readonly IRepository<LoanCollateral> _collaterals;
    private readonly IRepository<Loan> _loans;

    public CollateralService(IRepository<LoanCollateral> collaterals, IRepository<Loan> loans)
    {
        _collaterals = collaterals;
        _loans = loans;
    }

    public async Task<IReadOnlyList<LoanCollateral>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanCollateral> collaterals = await _collaterals.GetAllAsync(cancellationToken);
        return collaterals.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public async Task<Result<LoanCollateral>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanCollateral? collateral = await _collaterals.GetByIdAsync(id, cancellationToken);
        if (collateral is null)
        {
            return Result<LoanCollateral>.Failure("Loan collateral not found.");
        }

        return Result<LoanCollateral>.Success(collateral);
    }

    public async Task<Result<LoanCollateral>> CreateAsync(LoanCollateral collateral, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(collateral, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<LoanCollateral>.Failure(validation.Error!);
        }

        await _collaterals.AddAsync(collateral, cancellationToken);
        return Result<LoanCollateral>.Success(collateral);
    }

    public async Task<Result<LoanCollateral>> UpdateAsync(LoanCollateral collateral, CancellationToken cancellationToken = default)
    {
        LoanCollateral? existing = await _collaterals.GetByIdAsync(collateral.Id, cancellationToken);
        if (existing is null)
        {
            return Result<LoanCollateral>.Failure("Loan collateral not found.");
        }

        Result validation = await ValidateAsync(collateral, collateral.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<LoanCollateral>.Failure(validation.Error!);
        }

        await _collaterals.UpdateAsync(collateral, cancellationToken);
        return Result<LoanCollateral>.Success(collateral);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanCollateral? collateral = await _collaterals.GetByIdAsync(id, cancellationToken);
        if (collateral is null)
        {
            return Result.Failure("Loan collateral not found.");
        }

        await _collaterals.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _collaterals.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<LoanCollateral>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<LoanCollateral> collaterals = await _collaterals.FindAsync(
            c => c.CollateralType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return collaterals.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public async Task<Result<LoanCollateral>> ReleaseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanCollateral? collateral = await _collaterals.GetByIdAsync(id, cancellationToken);
        if (collateral is null)
        {
            return Result<LoanCollateral>.Failure("Loan collateral not found.");
        }

        if (collateral.Status != CollateralStatus.Active)
        {
            return Result<LoanCollateral>.Failure("Only an active collateral can be released.");
        }

        collateral.Status = CollateralStatus.Released;
        await _collaterals.UpdateAsync(collateral, cancellationToken);
        return Result<LoanCollateral>.Success(collateral);
    }

    public async Task<Result<LoanCollateral>> SeizeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanCollateral? collateral = await _collaterals.GetByIdAsync(id, cancellationToken);
        if (collateral is null)
        {
            return Result<LoanCollateral>.Failure("Loan collateral not found.");
        }

        if (collateral.Status != CollateralStatus.Active)
        {
            return Result<LoanCollateral>.Failure("Only an active collateral can be seized.");
        }

        collateral.Status = CollateralStatus.Seized;
        await _collaterals.UpdateAsync(collateral, cancellationToken);
        return Result<LoanCollateral>.Success(collateral);
    }

    private async Task<Result> ValidateAsync(LoanCollateral collateral, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (collateral.EstimatedValue <= 0)
        {
            return Result.Failure("Estimated value must be greater than zero.");
        }

        Loan? loan = await _loans.GetByIdAsync(collateral.LoanId, cancellationToken);
        if (loan is null)
        {
            return Result.Failure("Loan not found.");
        }

        IReadOnlyList<LoanCollateral> duplicates = await _collaterals.FindAsync(
            c => c.Id != excludeId && c.LoanId == collateral.LoanId && c.CollateralType == collateral.CollateralType && c.Status == CollateralStatus.Active, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("An active collateral of this type already exists for this loan.");
        }

        return Result.Success();
    }
}
