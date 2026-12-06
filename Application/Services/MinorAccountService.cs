using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class MinorAccountService : IMinorAccountService
{
    private readonly IRepository<MinorAccount> _minorAccounts;
    private readonly IRepository<GuardianConsent> _consents;
    private readonly IAccountRepository _accounts;
    private readonly ICustomerRepository _customers;

    public MinorAccountService(IRepository<MinorAccount> minorAccounts, IRepository<GuardianConsent> consents, IAccountRepository accounts, ICustomerRepository customers)
    {
        _minorAccounts = minorAccounts;
        _consents = consents;
        _accounts = accounts;
        _customers = customers;
    }

    public async Task<IReadOnlyList<MinorAccount>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MinorAccount> items = await _minorAccounts.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<MinorAccount>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MinorAccount? entity = await _minorAccounts.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<MinorAccount>.Failure("Minor account not found.");
        }

        return Result<MinorAccount>.Success(entity);
    }

    public async Task<Result<MinorAccount>> CreateAsync(MinorAccount entity, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entity.MinorFullName))
        {
            return Result<MinorAccount>.Failure("Minor full name is required.");
        }

        if (entity.DailyLimit <= 0)
        {
            return Result<MinorAccount>.Failure("Daily limit must be greater than zero.");
        }

        if (entity.MinorBirthDate.Date >= DateTime.Today)
        {
            return Result<MinorAccount>.Failure("Minor birth date must be in the past.");
        }

        Account? account = await _accounts.GetByIdAsync(entity.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<MinorAccount>.Failure("Account not found.");
        }

        Customer? guardian = await _customers.GetByIdAsync(entity.GuardianCustomerId, cancellationToken);
        if (guardian is null)
        {
            return Result<MinorAccount>.Failure("Guardian not found.");
        }

        entity.Status = MinorAccountStatus.Active;
        await _minorAccounts.AddAsync(entity, cancellationToken);
        return Result<MinorAccount>.Success(entity);
    }

    public async Task<Result<MinorAccount>> UpdateAsync(MinorAccount entity, CancellationToken cancellationToken = default)
    {
        MinorAccount? existing = await _minorAccounts.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<MinorAccount>.Failure("Minor account not found.");
        }

        await _minorAccounts.UpdateAsync(entity, cancellationToken);
        return Result<MinorAccount>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MinorAccount? entity = await _minorAccounts.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Minor account not found.");
        }

        await _minorAccounts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _minorAccounts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<GuardianConsent>> RequestConsentAsync(Guid minorAccountId, Guid guardianCustomerId, string operation, decimal amount, CancellationToken cancellationToken = default)
    {
        MinorAccount? minorAccount = await _minorAccounts.GetByIdAsync(minorAccountId, cancellationToken);
        if (minorAccount is null)
        {
            return Result<GuardianConsent>.Failure("Minor account not found.");
        }

        if (minorAccount.Status != MinorAccountStatus.Active)
        {
            return Result<GuardianConsent>.Failure("Minor account is not active.");
        }

        if (minorAccount.GuardianCustomerId != guardianCustomerId)
        {
            return Result<GuardianConsent>.Failure("Only the guardian can approve operations.");
        }

        if (string.IsNullOrWhiteSpace(operation))
        {
            return Result<GuardianConsent>.Failure("Operation is required.");
        }

        if (amount <= 0)
        {
            return Result<GuardianConsent>.Failure("Amount must be greater than zero.");
        }

        GuardianConsent consent = new()
        {
            MinorAccountId = minorAccount.Id,
            GuardianCustomerId = guardianCustomerId,
            Operation = operation,
            Amount = amount,
            Status = GuardianConsentStatus.Pending,
            RequestedDate = DateTime.UtcNow
        };
        await _consents.AddAsync(consent, cancellationToken);
        return Result<GuardianConsent>.Success(consent);
    }

    public async Task<Result<GuardianConsent>> DecideConsentAsync(Guid consentId, bool approve, CancellationToken cancellationToken = default)
    {
        GuardianConsent? consent = await _consents.GetByIdAsync(consentId, cancellationToken);
        if (consent is null)
        {
            return Result<GuardianConsent>.Failure("Guardian consent not found.");
        }

        if (consent.Status != GuardianConsentStatus.Pending)
        {
            return Result<GuardianConsent>.Failure("Only a pending consent can be decided.");
        }

        consent.Status = approve ? GuardianConsentStatus.Approved : GuardianConsentStatus.Rejected;
        consent.DecidedDate = DateTime.UtcNow;
        await _consents.UpdateAsync(consent, cancellationToken);
        return Result<GuardianConsent>.Success(consent);
    }
    public async Task<IReadOnlyList<GuardianConsent>> ListConsentsAsync(Guid minorAccountId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<GuardianConsent> consents = await _consents.FindAsync(c => c.MinorAccountId == minorAccountId, cancellationToken);
        return consents.OrderByDescending(c => c.RequestedDate).ToList();
    }

}
