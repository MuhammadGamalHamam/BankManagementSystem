using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ChequeService : IChequeService
{
    private readonly IRepository<Cheque> _cheques;
    private readonly IAccountRepository _accounts;

    public ChequeService(IRepository<Cheque> cheques, IAccountRepository accounts)
    {
        _cheques = cheques;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<Cheque>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Cheque> cheques = await _cheques.GetAllAsync(cancellationToken);
        return cheques.OrderByDescending(c => c.IssueDate).ToList();
    }

    public async Task<IReadOnlyList<Cheque>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Cheque> cheques = await _cheques.FindAsync(c => c.AccountId == accountId, cancellationToken);
        return cheques.OrderByDescending(c => c.IssueDate).ToList();
    }

    public async Task<Result<Cheque>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Cheque? cheque = await _cheques.GetByIdAsync(id, cancellationToken);
        if (cheque is null)
        {
            return Result<Cheque>.Failure("Cheque not found.");
        }

        return Result<Cheque>.Success(cheque);
    }

    public async Task<Result<Cheque>> CreateAsync(Cheque cheque, CancellationToken cancellationToken = default)
    {
        if (cheque.Amount <= 0)
        {
            return Result<Cheque>.Failure("Amount must be greater than zero.");
        }

        Account? account = await _accounts.GetByIdAsync(cheque.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<Cheque>.Failure("Account not found.");
        }

        IReadOnlyList<Cheque> matches = await _cheques.FindAsync(
            c => c.AccountId == cheque.AccountId && string.Equals(c.ChequeNumber, cheque.ChequeNumber, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (matches.Count > 0)
        {
            return Result<Cheque>.Failure("Cheque number already exists for this account.");
        }

        await _cheques.AddAsync(cheque, cancellationToken);
        return Result<Cheque>.Success(cheque);
    }

    public async Task<Result<Cheque>> ClearAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Cheque? cheque = await _cheques.GetByIdAsync(id, cancellationToken);
        if (cheque is null)
        {
            return Result<Cheque>.Failure("Cheque not found.");
        }

        if (cheque.Status != ChequeStatus.Issued)
        {
            return Result<Cheque>.Failure("Only an issued cheque can be cleared.");
        }

        cheque.Status = ChequeStatus.Cleared;
        cheque.ClearDate = DateTime.Today;
        await _cheques.UpdateAsync(cheque, cancellationToken);
        return Result<Cheque>.Success(cheque);
    }

    public async Task<Result<Cheque>> BounceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Cheque? cheque = await _cheques.GetByIdAsync(id, cancellationToken);
        if (cheque is null)
        {
            return Result<Cheque>.Failure("Cheque not found.");
        }

        if (cheque.Status != ChequeStatus.Issued)
        {
            return Result<Cheque>.Failure("Only an issued cheque can bounce.");
        }

        cheque.Status = ChequeStatus.Bounced;
        await _cheques.UpdateAsync(cheque, cancellationToken);
        return Result<Cheque>.Success(cheque);
    }

    public async Task<Result<Cheque>> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Cheque? cheque = await _cheques.GetByIdAsync(id, cancellationToken);
        if (cheque is null)
        {
            return Result<Cheque>.Failure("Cheque not found.");
        }

        if (cheque.Status != ChequeStatus.Issued)
        {
            return Result<Cheque>.Failure("Only an issued cheque can be cancelled.");
        }

        cheque.Status = ChequeStatus.Cancelled;
        await _cheques.UpdateAsync(cheque, cancellationToken);
        return Result<Cheque>.Success(cheque);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Cheque? cheque = await _cheques.GetByIdAsync(id, cancellationToken);
        if (cheque is null)
        {
            return Result.Failure("Cheque not found.");
        }

        await _cheques.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _cheques.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
