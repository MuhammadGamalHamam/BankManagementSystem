using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class RestructureService : IRestructureService
{
    private readonly IRepository<LoanRestructure> _restructures;
    private readonly IRepository<Loan> _loans;

    public RestructureService(IRepository<LoanRestructure> restructures, IRepository<Loan> loans)
    {
        _restructures = restructures;
        _loans = loans;
    }

    public async Task<IReadOnlyList<LoanRestructure>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanRestructure> restructures = await _restructures.GetAllAsync(cancellationToken);
        return restructures.OrderByDescending(r => r.CreatedAt).ToList();
    }

    public async Task<Result<LoanRestructure>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanRestructure? restructure = await _restructures.GetByIdAsync(id, cancellationToken);
        if (restructure is null)
        {
            return Result<LoanRestructure>.Failure("Loan restructure not found.");
        }

        return Result<LoanRestructure>.Success(restructure);
    }

    public async Task<Result<LoanRestructure>> CreateAsync(LoanRestructure restructure, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(restructure, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<LoanRestructure>.Failure(validation.Error!);
        }

        await _restructures.AddAsync(restructure, cancellationToken);
        return Result<LoanRestructure>.Success(restructure);
    }

    public async Task<Result<LoanRestructure>> UpdateAsync(LoanRestructure restructure, CancellationToken cancellationToken = default)
    {
        LoanRestructure? existing = await _restructures.GetByIdAsync(restructure.Id, cancellationToken);
        if (existing is null)
        {
            return Result<LoanRestructure>.Failure("Loan restructure not found.");
        }

        Result validation = await ValidateAsync(restructure, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<LoanRestructure>.Failure(validation.Error!);
        }

        await _restructures.UpdateAsync(restructure, cancellationToken);
        return Result<LoanRestructure>.Success(restructure);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanRestructure? restructure = await _restructures.GetByIdAsync(id, cancellationToken);
        if (restructure is null)
        {
            return Result.Failure("Loan restructure not found.");
        }

        await _restructures.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _restructures.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<LoanRestructure>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<LoanRestructure> restructures = await _restructures.FindAsync(
            r => r.Status.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                || r.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return restructures.OrderByDescending(r => r.CreatedAt).ToList();
    }

    public async Task<Result<LoanRestructure>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanRestructure? restructure = await _restructures.GetByIdAsync(id, cancellationToken);
        if (restructure is null)
        {
            return Result<LoanRestructure>.Failure("Loan restructure not found.");
        }

        if (restructure.Status != RestructureStatus.Pending)
        {
            return Result<LoanRestructure>.Failure("Only a pending restructure can be approved.");
        }

        Loan? loan = await _loans.GetByIdAsync(restructure.LoanId, cancellationToken);
        if (loan is null)
        {
            return Result<LoanRestructure>.Failure("Loan not found.");
        }

        loan.TermMonths = restructure.NewTermMonths;
        loan.InterestRate = restructure.NewRate;
        await _loans.UpdateAsync(loan, cancellationToken);
        restructure.Status = RestructureStatus.Approved;
        restructure.ApprovedAt = DateTime.UtcNow;
        await _restructures.UpdateAsync(restructure, cancellationToken);
        return Result<LoanRestructure>.Success(restructure);
    }

    public async Task<Result<LoanRestructure>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoanRestructure? restructure = await _restructures.GetByIdAsync(id, cancellationToken);
        if (restructure is null)
        {
            return Result<LoanRestructure>.Failure("Loan restructure not found.");
        }

        if (restructure.Status != RestructureStatus.Pending)
        {
            return Result<LoanRestructure>.Failure("Only a pending restructure can be rejected.");
        }

        restructure.Status = RestructureStatus.Rejected;
        await _restructures.UpdateAsync(restructure, cancellationToken);
        return Result<LoanRestructure>.Success(restructure);
    }

    private async Task<Result> ValidateAsync(LoanRestructure restructure, CancellationToken cancellationToken)
    {
        if (restructure.NewTermMonths <= restructure.OldTermMonths)
        {
            return Result.Failure("The new term must be longer than the old term.");
        }

        if (restructure.NewRate <= 0)
        {
            return Result.Failure("New rate must be greater than zero.");
        }

        Loan? loan = await _loans.GetByIdAsync(restructure.LoanId, cancellationToken);
        if (loan is null)
        {
            return Result.Failure("Loan not found.");
        }

        if (loan.Status != LoanStatus.Active)
        {
            return Result.Failure("Only an active loan can be restructured.");
        }

        return Result.Success();
    }
}
