using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class AccountService : IAccountService
{
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<Branch> _branches;
    private readonly IAuditService? _auditService;

    public AccountService(IAccountRepository accounts, IRepository<Customer> customers, IRepository<Branch> branches, IAuditService? auditService = null)
    {
        _accounts = accounts;
        _customers = customers;
        _branches = branches;
        _auditService = auditService;
    }

    public async Task<IReadOnlyList<Account>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        return accounts.OrderBy(a => a.AccountNumber).ToList();
    }

    public async Task<IReadOnlyList<Account>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Account> accounts = await _accounts.FindAsync(a => a.CustomerId == customerId, cancellationToken);
        return accounts.OrderBy(a => a.AccountNumber).ToList();
    }

    public async Task<Result<Account>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Account? account = await _accounts.GetByIdAsync(id, cancellationToken);
        if (account is null)
        {
            return Result<Account>.Failure("Account not found.");
        }

        return Result<Account>.Success(account);
    }

    public async Task<Result<Account>> GetByNumberAsync(string accountNumber, CancellationToken cancellationToken = default)
    {
        if (!AccountNumber.TryParse(accountNumber, out AccountNumber parsedNumber))
        {
            return Result<Account>.Failure("Account not found.");
        }

        Account? account = await _accounts.GetByNumberAsync(parsedNumber, cancellationToken);
        if (account is null)
        {
            return Result<Account>.Failure("Account not found.");
        }

        return Result<Account>.Success(account);
    }

    public async Task<Result<Account>> CreateAsync(Account account, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(account, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Account>.Failure(validation.Error!);
        }

        Account typedAccount = account.AccountType switch
        {
            AccountType.Savings => new SavingsAccount(account.Id, account.CustomerId, account.BranchId, account.AccountNumber, account.Currency, account.Balance, account.Status, account.OpenedDate, account.InterestRate, account.OverdraftLimit),
            AccountType.Checking => new CheckingAccount(account.Id, account.CustomerId, account.BranchId, account.AccountNumber, account.Currency, account.Balance, account.Status, account.OpenedDate, account.InterestRate, account.OverdraftLimit),
            AccountType.FixedDeposit => new FixedDepositAccount(account.Id, account.CustomerId, account.BranchId, account.AccountNumber, account.Currency, account.Balance, account.Status, account.OpenedDate, account.InterestRate, account.OverdraftLimit),
            _ => account
        };
        await _accounts.AddAsync(typedAccount, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Created", "Account", typedAccount.Id.ToString(), $"Account {typedAccount.AccountNumber} created.", cancellationToken);
        }

        return Result<Account>.Success(typedAccount);
    }

    public async Task<Result<Account>> UpdateAsync(Account account, CancellationToken cancellationToken = default)
    {
        Account? existing = await _accounts.GetByIdAsync(account.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Account>.Failure("Account not found.");
        }

        Result validation = await ValidateAsync(account, account.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Account>.Failure(validation.Error!);
        }

        await _accounts.UpdateAsync(account, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Updated", "Account", account.Id.ToString(), $"Account {account.AccountNumber} updated.", cancellationToken);
        }

        return Result<Account>.Success(account);
    }

    public async Task<Result<Account>> CloseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Account? account = await _accounts.GetByIdAsync(id, cancellationToken);
        if (account is null)
        {
            return Result<Account>.Failure("Account not found.");
        }

        if (account.Status != AccountStatus.Active)
        {
            return Result<Account>.Failure("Only an active account can be closed.");
        }

        account.Status = AccountStatus.Closed;
        await _accounts.UpdateAsync(account, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Updated", "Account", account.Id.ToString(), $"Account {account.AccountNumber} closed.", cancellationToken);
        }

        return Result<Account>.Success(account);
    }

    public async Task<Result<Account>> FreezeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Account? account = await _accounts.GetByIdAsync(id, cancellationToken);
        if (account is null)
        {
            return Result<Account>.Failure("Account not found.");
        }

        if (account.Status != AccountStatus.Active)
        {
            return Result<Account>.Failure("Only an active account can be frozen.");
        }

        account.Status = AccountStatus.Frozen;
        await _accounts.UpdateAsync(account, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Updated", "Account", account.Id.ToString(), $"Account {account.AccountNumber} frozen.", cancellationToken);
        }

        return Result<Account>.Success(account);
    }

    public async Task<Result<Account>> UnfreezeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Account? account = await _accounts.GetByIdAsync(id, cancellationToken);
        if (account is null)
        {
            return Result<Account>.Failure("Account not found.");
        }

        if (account.Status != AccountStatus.Frozen)
        {
            return Result<Account>.Failure("Only a frozen account can be unfrozen.");
        }

        account.Status = AccountStatus.Active;
        await _accounts.UpdateAsync(account, cancellationToken);
        if (_auditService is not null)
        {
            await _auditService.LogAsync("System", "Updated", "Account", account.Id.ToString(), $"Account {account.AccountNumber} unfrozen.", cancellationToken);
        }

        return Result<Account>.Success(account);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Account? account = await _accounts.GetByIdAsync(id, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        await _accounts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _accounts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(Account account, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(account.AccountNumber.Value))
        {
            return Result.Failure("Account number is required.");
        }

        if (account.Balance.Amount < 0)
        {
            return Result.Failure("Balance cannot be negative.");
        }

        Account? byNumber = await _accounts.GetByNumberAsync(account.AccountNumber, cancellationToken);
        if (byNumber is not null && byNumber.Id != excludeId)
        {
            return Result.Failure("Account number already exists.");
        }

        Customer? customer = await _customers.GetByIdAsync(account.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        Branch? branch = await _branches.GetByIdAsync(account.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result.Failure("Branch not found.");
        }

        return Result.Success();
    }
}
