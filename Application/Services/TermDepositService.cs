using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class TermDepositService : ITermDepositService
{
    private readonly IRepository<TermDeposit> _deposits;
    private readonly IAccountRepository _accounts;

    public TermDepositService(IRepository<TermDeposit> deposits, IAccountRepository accounts)
    {
        _deposits = deposits;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<TermDeposit>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TermDeposit> deposits = await _deposits.GetAllAsync(cancellationToken);
        return deposits.OrderByDescending(d => d.StartDate).ToList();
    }

    public async Task<Result<TermDeposit>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TermDeposit? deposit = await _deposits.GetByIdAsync(id, cancellationToken);
        if (deposit is null)
        {
            return Result<TermDeposit>.Failure("Term deposit not found.");
        }

        return Result<TermDeposit>.Success(deposit);
    }

    public async Task<Result<TermDeposit>> CreateAsync(TermDeposit deposit, CancellationToken cancellationToken = default)
    {
        if (deposit.Principal <= 0)
        {
            return Result<TermDeposit>.Failure("Principal must be greater than zero.");
        }

        if (deposit.MaturityDate <= deposit.StartDate)
        {
            return Result<TermDeposit>.Failure("Maturity date must be after the start date.");
        }

        Account? account = await _accounts.GetByIdAsync(deposit.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<TermDeposit>.Failure("Account not found.");
        }

        deposit.MaturityAmount = deposit.Principal + deposit.Principal * deposit.InterestRate / 100 * (decimal)(deposit.MaturityDate - deposit.StartDate).TotalDays / 365;
        deposit.Status = TermDepositStatus.Active;
        await _deposits.AddAsync(deposit, cancellationToken);
        return Result<TermDeposit>.Success(deposit);
    }

    public async Task<Result<TermDeposit>> CloseEarlyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TermDeposit? deposit = await _deposits.GetByIdAsync(id, cancellationToken);
        if (deposit is null)
        {
            return Result<TermDeposit>.Failure("Term deposit not found.");
        }

        try
        {
            deposit.WithdrawEarly();
        }
        catch (ValidationException ex)
        {
            return Result<TermDeposit>.Failure(ex.Message);
        }

        await _deposits.UpdateAsync(deposit, cancellationToken);
        return Result<TermDeposit>.Success(deposit);
    }

    public async Task<int> MatureDueAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TermDeposit> due = await _deposits.FindAsync(
            d => d.Status == TermDepositStatus.Active && d.MaturityDate.Date <= DateTime.Today, cancellationToken);
        foreach (TermDeposit deposit in due)
        {
            deposit.Status = TermDepositStatus.Matured;
            await _deposits.UpdateAsync(deposit, cancellationToken);
        }

        return due.Count;
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TermDeposit? deposit = await _deposits.GetByIdAsync(id, cancellationToken);
        if (deposit is null)
        {
            return Result.Failure("Term deposit not found.");
        }

        await _deposits.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _deposits.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
