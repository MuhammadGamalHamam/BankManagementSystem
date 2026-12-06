using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class JointAccountService : IJointAccountService
{
    private readonly IRepository<JointAccount> _jointAccounts;
    private readonly IAccountRepository _accounts;
    private readonly ICustomerRepository _customers;

    public JointAccountService(IRepository<JointAccount> jointAccounts, IAccountRepository accounts, ICustomerRepository customers)
    {
        _jointAccounts = jointAccounts;
        _accounts = accounts;
        _customers = customers;
    }

    public async Task<IReadOnlyList<JointAccount>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccounts.GetAllAsync(cancellationToken);
        return jointAccounts.OrderByDescending(j => j.CreatedAt).ToList();
    }

    public async Task<Result<JointAccount>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        JointAccount? jointAccount = await _jointAccounts.GetByIdAsync(id, cancellationToken);
        if (jointAccount is null)
        {
            return Result<JointAccount>.Failure("Joint account not found.");
        }

        return Result<JointAccount>.Success(jointAccount);
    }

    public async Task<Result<JointAccount>> CreateAsync(JointAccount jointAccount, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(jointAccount, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<JointAccount>.Failure(validation.Error!);
        }

        await _jointAccounts.AddAsync(jointAccount, cancellationToken);
        return Result<JointAccount>.Success(jointAccount);
    }

    public async Task<Result<JointAccount>> UpdateAsync(JointAccount jointAccount, CancellationToken cancellationToken = default)
    {
        JointAccount? existing = await _jointAccounts.GetByIdAsync(jointAccount.Id, cancellationToken);
        if (existing is null)
        {
            return Result<JointAccount>.Failure("Joint account not found.");
        }

        Result validation = await ValidateAsync(jointAccount, jointAccount.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<JointAccount>.Failure(validation.Error!);
        }

        await _jointAccounts.UpdateAsync(jointAccount, cancellationToken);
        return Result<JointAccount>.Success(jointAccount);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        JointAccount? jointAccount = await _jointAccounts.GetByIdAsync(id, cancellationToken);
        if (jointAccount is null)
        {
            return Result.Failure("Joint account not found.");
        }

        if (jointAccount.CanWithdraw)
        {
            IReadOnlyList<JointAccount> others = await _jointAccounts.FindAsync(
                j => j.AccountId == jointAccount.AccountId && j.Id != id && j.CanWithdraw, cancellationToken);
            if (others.Count == 0)
            {
                return Result.Failure("Cannot remove the only holder allowed to withdraw.");
            }
        }

        await _jointAccounts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _jointAccounts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<JointAccount>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<JointAccount> jointAccounts = await _jointAccounts.GetAllAsync(cancellationToken);
        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        HashSet<Guid> matchingAccountIds = accounts
            .Where(a => a.AccountNumber.Value.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Id)
            .ToHashSet();
        return jointAccounts
            .Where(j => matchingAccountIds.Contains(j.AccountId)
                || j.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(j => j.CreatedAt)
            .ToList();
    }

    private async Task<Result> ValidateAsync(JointAccount jointAccount, Guid? excludeId, CancellationToken cancellationToken)
    {
        Account? account = await _accounts.GetByIdAsync(jointAccount.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        Customer? customer = await _customers.GetByIdAsync(jointAccount.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        if (jointAccount.CustomerId == account.CustomerId)
        {
            return Result.Failure("The joint holder cannot be the account owner.");
        }

        IReadOnlyList<JointAccount> duplicates = await _jointAccounts.FindAsync(
            j => j.Id != excludeId && j.AccountId == jointAccount.AccountId && j.CustomerId == jointAccount.CustomerId, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("This customer is already a joint holder on this account.");
        }

        IReadOnlyList<JointAccount> holders = await _jointAccounts.FindAsync(
            j => j.Id != excludeId && j.AccountId == jointAccount.AccountId, cancellationToken);
        if (holders.Count >= 3)
        {
            return Result.Failure("An account can have at most 3 joint holders.");
        }

        return Result.Success();
    }
}
