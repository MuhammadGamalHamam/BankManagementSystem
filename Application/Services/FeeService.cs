using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class FeeService : IFeeService
{
    private readonly IRepository<Fee> _fees;
    private readonly IAccountRepository _accounts;

    public FeeService(IRepository<Fee> fees, IAccountRepository accounts)
    {
        _fees = fees;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<Fee>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Fee> fees = await _fees.GetAllAsync(cancellationToken);
        return fees.OrderByDescending(f => f.FeeDate).ToList();
    }

    public async Task<IReadOnlyList<Fee>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Fee> fees = await _fees.FindAsync(f => f.AccountId == accountId, cancellationToken);
        return fees.OrderByDescending(f => f.FeeDate).ToList();
    }

    public async Task<Result<Fee>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Fee? fee = await _fees.GetByIdAsync(id, cancellationToken);
        if (fee is null)
        {
            return Result<Fee>.Failure("Fee not found.");
        }

        return Result<Fee>.Success(fee);
    }

    public async Task<Result<Fee>> CreateAsync(Fee fee, CancellationToken cancellationToken = default)
    {
        if (fee.Amount <= 0)
        {
            return Result<Fee>.Failure("Amount must be greater than zero.");
        }

        Account? account = await _accounts.GetByIdAsync(fee.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<Fee>.Failure("Account not found.");
        }

        await _fees.AddAsync(fee, cancellationToken);
        return Result<Fee>.Success(fee);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Fee? fee = await _fees.GetByIdAsync(id, cancellationToken);
        if (fee is null)
        {
            return Result.Failure("Fee not found.");
        }

        await _fees.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _fees.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
