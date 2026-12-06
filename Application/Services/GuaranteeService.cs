using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class GuaranteeService : IGuaranteeService
{
    private readonly IRepository<BankGuarantee> _guarantees;
    private readonly ICustomerRepository _customers;

    public GuaranteeService(IRepository<BankGuarantee> guarantees, ICustomerRepository customers)
    {
        _guarantees = guarantees;
        _customers = customers;
    }

    public async Task<IReadOnlyList<BankGuarantee>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BankGuarantee> guarantees = await _guarantees.GetAllAsync(cancellationToken);
        return guarantees.OrderByDescending(g => g.CreatedAt).ToList();
    }

    public async Task<Result<BankGuarantee>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BankGuarantee? guarantee = await _guarantees.GetByIdAsync(id, cancellationToken);
        if (guarantee is null)
        {
            return Result<BankGuarantee>.Failure("Bank guarantee not found.");
        }

        return Result<BankGuarantee>.Success(guarantee);
    }

    public async Task<Result<BankGuarantee>> CreateAsync(BankGuarantee guarantee, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(guarantee, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<BankGuarantee>.Failure(validation.Error!);
        }

        await _guarantees.AddAsync(guarantee, cancellationToken);
        return Result<BankGuarantee>.Success(guarantee);
    }

    public async Task<Result<BankGuarantee>> UpdateAsync(BankGuarantee guarantee, CancellationToken cancellationToken = default)
    {
        BankGuarantee? existing = await _guarantees.GetByIdAsync(guarantee.Id, cancellationToken);
        if (existing is null)
        {
            return Result<BankGuarantee>.Failure("Bank guarantee not found.");
        }

        Result validation = await ValidateAsync(guarantee, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<BankGuarantee>.Failure(validation.Error!);
        }

        await _guarantees.UpdateAsync(guarantee, cancellationToken);
        return Result<BankGuarantee>.Success(guarantee);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BankGuarantee? guarantee = await _guarantees.GetByIdAsync(id, cancellationToken);
        if (guarantee is null)
        {
            return Result.Failure("Bank guarantee not found.");
        }

        await _guarantees.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _guarantees.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<BankGuarantee>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<BankGuarantee> guarantees = await _guarantees.FindAsync(
            g => g.Status.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                || g.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return guarantees.OrderByDescending(g => g.CreatedAt).ToList();
    }

    public async Task<Result<BankGuarantee>> CallAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BankGuarantee? guarantee = await _guarantees.GetByIdAsync(id, cancellationToken);
        if (guarantee is null)
        {
            return Result<BankGuarantee>.Failure("Bank guarantee not found.");
        }

        if (guarantee.Status != GuaranteeStatus.Active)
        {
            return Result<BankGuarantee>.Failure("Only an active guarantee can be called.");
        }

        guarantee.Status = GuaranteeStatus.Called;
        await _guarantees.UpdateAsync(guarantee, cancellationToken);
        return Result<BankGuarantee>.Success(guarantee);
    }

    public async Task<Result<BankGuarantee>> ReleaseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BankGuarantee? guarantee = await _guarantees.GetByIdAsync(id, cancellationToken);
        if (guarantee is null)
        {
            return Result<BankGuarantee>.Failure("Bank guarantee not found.");
        }

        if (guarantee.Status != GuaranteeStatus.Active)
        {
            return Result<BankGuarantee>.Failure("Only an active guarantee can be released.");
        }

        guarantee.Status = GuaranteeStatus.Released;
        await _guarantees.UpdateAsync(guarantee, cancellationToken);
        return Result<BankGuarantee>.Success(guarantee);
    }

    private async Task<Result> ValidateAsync(BankGuarantee guarantee, CancellationToken cancellationToken)
    {
        if (guarantee.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (guarantee.ExpiryDate <= guarantee.IssueDate)
        {
            return Result.Failure("Expiry date must be after the issue date.");
        }

        Customer? customer = await _customers.GetByIdAsync(guarantee.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        return Result.Success();
    }
}
