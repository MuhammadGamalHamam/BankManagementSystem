using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ChequeBookService : IChequeBookService
{
    private readonly IRepository<ChequeBook> _chequeBooks;
    private readonly IRepository<Account> _accounts;

    public ChequeBookService(IRepository<ChequeBook> chequeBooks, IRepository<Account> accounts)
    {
        _chequeBooks = chequeBooks;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<ChequeBook>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ChequeBook> chequeBooks = await _chequeBooks.GetAllAsync(cancellationToken);
        return chequeBooks.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public async Task<Result<ChequeBook>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ChequeBook? chequeBook = await _chequeBooks.GetByIdAsync(id, cancellationToken);
        if (chequeBook is null)
        {
            return Result<ChequeBook>.Failure("Cheque book not found.");
        }

        return Result<ChequeBook>.Success(chequeBook);
    }

    public async Task<Result<ChequeBook>> CreateAsync(ChequeBook chequeBook, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(chequeBook, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ChequeBook>.Failure(validation.Error!);
        }

        await _chequeBooks.AddAsync(chequeBook, cancellationToken);
        return Result<ChequeBook>.Success(chequeBook);
    }

    public async Task<Result<ChequeBook>> UpdateAsync(ChequeBook chequeBook, CancellationToken cancellationToken = default)
    {
        ChequeBook? existing = await _chequeBooks.GetByIdAsync(chequeBook.Id, cancellationToken);
        if (existing is null)
        {
            return Result<ChequeBook>.Failure("Cheque book not found.");
        }

        Result validation = await ValidateAsync(chequeBook, chequeBook.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ChequeBook>.Failure(validation.Error!);
        }

        await _chequeBooks.UpdateAsync(chequeBook, cancellationToken);
        return Result<ChequeBook>.Success(chequeBook);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ChequeBook? chequeBook = await _chequeBooks.GetByIdAsync(id, cancellationToken);
        if (chequeBook is null)
        {
            return Result.Failure("Cheque book not found.");
        }

        await _chequeBooks.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _chequeBooks.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<ChequeBook>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<ChequeBook> chequeBooks = await _chequeBooks.FindAsync(
            c => c.ChequeBookNumber.Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return chequeBooks.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public async Task<Result<ChequeBook>> ActivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ChequeBook? chequeBook = await _chequeBooks.GetByIdAsync(id, cancellationToken);
        if (chequeBook is null)
        {
            return Result<ChequeBook>.Failure("Cheque book not found.");
        }

        if (chequeBook.Status != ChequeBookStatus.Issued)
        {
            return Result<ChequeBook>.Failure("Only an issued cheque book can be activated.");
        }

        IReadOnlyList<ChequeBook> duplicates = await _chequeBooks.FindAsync(
            c => c.Id != id && c.AccountId == chequeBook.AccountId && c.Status == ChequeBookStatus.Active, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<ChequeBook>.Failure("Account already has an active cheque book.");
        }

        chequeBook.Status = ChequeBookStatus.Active;
        await _chequeBooks.UpdateAsync(chequeBook, cancellationToken);
        return Result<ChequeBook>.Success(chequeBook);
    }

    public async Task<Result<ChequeBook>> MarkExhaustedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ChequeBook? chequeBook = await _chequeBooks.GetByIdAsync(id, cancellationToken);
        if (chequeBook is null)
        {
            return Result<ChequeBook>.Failure("Cheque book not found.");
        }

        if (chequeBook.Status != ChequeBookStatus.Active)
        {
            return Result<ChequeBook>.Failure("Only an active cheque book can be marked exhausted.");
        }

        chequeBook.Status = ChequeBookStatus.Exhausted;
        await _chequeBooks.UpdateAsync(chequeBook, cancellationToken);
        return Result<ChequeBook>.Success(chequeBook);
    }

    public async Task<Result<ChequeBook>> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ChequeBook? chequeBook = await _chequeBooks.GetByIdAsync(id, cancellationToken);
        if (chequeBook is null)
        {
            return Result<ChequeBook>.Failure("Cheque book not found.");
        }

        if (chequeBook.Status != ChequeBookStatus.Issued && chequeBook.Status != ChequeBookStatus.Active)
        {
            return Result<ChequeBook>.Failure("Only an issued or active cheque book can be cancelled.");
        }

        chequeBook.Status = ChequeBookStatus.Cancelled;
        await _chequeBooks.UpdateAsync(chequeBook, cancellationToken);
        return Result<ChequeBook>.Success(chequeBook);
    }

    private async Task<Result> ValidateAsync(ChequeBook chequeBook, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(chequeBook.ChequeBookNumber))
        {
            return Result.Failure("Cheque book number is required.");
        }

        if (chequeBook.EndChequeNumber <= chequeBook.StartChequeNumber)
        {
            return Result.Failure("End cheque number must be greater than start cheque number.");
        }

        Account? account = await _accounts.GetByIdAsync(chequeBook.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        if (chequeBook.Status == ChequeBookStatus.Active)
        {
            IReadOnlyList<ChequeBook> duplicates = await _chequeBooks.FindAsync(
                c => c.Id != excludeId && c.AccountId == chequeBook.AccountId && c.Status == ChequeBookStatus.Active, cancellationToken);
            if (duplicates.Count > 0)
            {
                return Result.Failure("Account already has an active cheque book.");
            }
        }

        return Result.Success();
    }
}
