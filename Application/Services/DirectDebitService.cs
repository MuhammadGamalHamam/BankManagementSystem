using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class DirectDebitService : IDirectDebitService
{
    private readonly IRepository<DebitAuthorization> _authorizations;
    private readonly IAccountRepository _accounts;

    public DirectDebitService(IRepository<DebitAuthorization> authorizations, IAccountRepository accounts)
    {
        _authorizations = authorizations;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<DebitAuthorization>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DebitAuthorization> authorizations = await _authorizations.GetAllAsync(cancellationToken);
        return authorizations.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public async Task<Result<DebitAuthorization>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DebitAuthorization? authorization = await _authorizations.GetByIdAsync(id, cancellationToken);
        if (authorization is null)
        {
            return Result<DebitAuthorization>.Failure("Debit authorization not found.");
        }

        return Result<DebitAuthorization>.Success(authorization);
    }

    public async Task<Result<DebitAuthorization>> CreateAsync(DebitAuthorization authorization, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(authorization, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<DebitAuthorization>.Failure(validation.Error!);
        }

        await _authorizations.AddAsync(authorization, cancellationToken);
        return Result<DebitAuthorization>.Success(authorization);
    }

    public async Task<Result<DebitAuthorization>> UpdateAsync(DebitAuthorization authorization, CancellationToken cancellationToken = default)
    {
        DebitAuthorization? existing = await _authorizations.GetByIdAsync(authorization.Id, cancellationToken);
        if (existing is null)
        {
            return Result<DebitAuthorization>.Failure("Debit authorization not found.");
        }

        Result validation = await ValidateAsync(authorization, authorization.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<DebitAuthorization>.Failure(validation.Error!);
        }

        await _authorizations.UpdateAsync(authorization, cancellationToken);
        return Result<DebitAuthorization>.Success(authorization);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DebitAuthorization? authorization = await _authorizations.GetByIdAsync(id, cancellationToken);
        if (authorization is null)
        {
            return Result.Failure("Debit authorization not found.");
        }

        await _authorizations.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _authorizations.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<DebitAuthorization>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<DebitAuthorization> authorizations = await _authorizations.FindAsync(
            a => a.MerchantName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || a.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return authorizations.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public async Task<Result<DebitAuthorization>> SetActiveAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        DebitAuthorization? authorization = await _authorizations.GetByIdAsync(id, cancellationToken);
        if (authorization is null)
        {
            return Result<DebitAuthorization>.Failure("Debit authorization not found.");
        }

        if (isActive)
        {
            IReadOnlyList<DebitAuthorization> duplicates = await _authorizations.FindAsync(
                a => a.Id != id && a.AccountId == authorization.AccountId && a.IsActive && string.Equals(a.MerchantName, authorization.MerchantName, StringComparison.OrdinalIgnoreCase), cancellationToken);
            if (duplicates.Count > 0)
            {
                return Result<DebitAuthorization>.Failure("An active mandate already exists for this merchant on this account.");
            }
        }

        authorization.IsActive = isActive;
        await _authorizations.UpdateAsync(authorization, cancellationToken);
        return Result<DebitAuthorization>.Success(authorization);
    }

    private async Task<Result> ValidateAsync(DebitAuthorization authorization, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (authorization.MaxAmount <= 0)
        {
            return Result.Failure("Maximum amount must be greater than zero.");
        }

        Account? account = await _accounts.GetByIdAsync(authorization.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        if (string.IsNullOrWhiteSpace(authorization.MerchantName))
        {
            return Result.Failure("Merchant name is required.");
        }

        if (authorization.IsActive)
        {
            IReadOnlyList<DebitAuthorization> duplicates = await _authorizations.FindAsync(
                a => a.Id != excludeId && a.AccountId == authorization.AccountId && a.IsActive && string.Equals(a.MerchantName, authorization.MerchantName, StringComparison.OrdinalIgnoreCase), cancellationToken);
            if (duplicates.Count > 0)
            {
                return Result.Failure("An active mandate already exists for this merchant on this account.");
            }
        }

        return Result.Success();
    }
}
