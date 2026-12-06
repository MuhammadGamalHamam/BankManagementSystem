using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class SafeBoxService : ISafeBoxService
{
    private readonly IRepository<SafeDepositBox> _boxes;
    private readonly IRepository<Branch> _branches;
    private readonly ICustomerRepository _customers;

    public SafeBoxService(IRepository<SafeDepositBox> boxes, IRepository<Branch> branches, ICustomerRepository customers)
    {
        _boxes = boxes;
        _branches = branches;
        _customers = customers;
    }

    public async Task<IReadOnlyList<SafeDepositBox>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SafeDepositBox> boxes = await _boxes.GetAllAsync(cancellationToken);
        return boxes.OrderBy(b => b.BoxNumber).ToList();
    }

    public async Task<Result<SafeDepositBox>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SafeDepositBox? box = await _boxes.GetByIdAsync(id, cancellationToken);
        if (box is null)
        {
            return Result<SafeDepositBox>.Failure("Safe deposit box not found.");
        }

        return Result<SafeDepositBox>.Success(box);
    }

    public async Task<Result<SafeDepositBox>> CreateAsync(SafeDepositBox box, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(box, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<SafeDepositBox>.Failure(validation.Error!);
        }

        await _boxes.AddAsync(box, cancellationToken);
        return Result<SafeDepositBox>.Success(box);
    }

    public async Task<Result<SafeDepositBox>> UpdateAsync(SafeDepositBox box, CancellationToken cancellationToken = default)
    {
        SafeDepositBox? existing = await _boxes.GetByIdAsync(box.Id, cancellationToken);
        if (existing is null)
        {
            return Result<SafeDepositBox>.Failure("Safe deposit box not found.");
        }

        Result validation = await ValidateAsync(box, box.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<SafeDepositBox>.Failure(validation.Error!);
        }

        await _boxes.UpdateAsync(box, cancellationToken);
        return Result<SafeDepositBox>.Success(box);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SafeDepositBox? box = await _boxes.GetByIdAsync(id, cancellationToken);
        if (box is null)
        {
            return Result.Failure("Safe deposit box not found.");
        }

        await _boxes.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _boxes.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<SafeDepositBox>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<SafeDepositBox> boxes = await _boxes.FindAsync(
            b => b.BoxNumber.Contains(term, StringComparison.OrdinalIgnoreCase)
                || b.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return boxes.OrderBy(b => b.BoxNumber).ToList();
    }

    public async Task<Result<SafeDepositBox>> RentAsync(Guid boxId, Guid customerId, CancellationToken cancellationToken = default)
    {
        SafeDepositBox? box = await _boxes.GetByIdAsync(boxId, cancellationToken);
        if (box is null)
        {
            return Result<SafeDepositBox>.Failure("Safe deposit box not found.");
        }

        Customer? customer = await _customers.GetByIdAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Result<SafeDepositBox>.Failure("Customer not found.");
        }

        if (box.Status != BoxStatus.Available)
        {
            return Result<SafeDepositBox>.Failure("Only an available box can be rented.");
        }

        box.CustomerId = customerId;
        box.Status = BoxStatus.Rented;
        box.RentedFrom = DateTime.Today;
        box.RentedUntil = DateTime.Today.AddYears(1);
        await _boxes.UpdateAsync(box, cancellationToken);
        return Result<SafeDepositBox>.Success(box);
    }

    public async Task<Result<SafeDepositBox>> ReturnAsync(Guid boxId, CancellationToken cancellationToken = default)
    {
        SafeDepositBox? box = await _boxes.GetByIdAsync(boxId, cancellationToken);
        if (box is null)
        {
            return Result<SafeDepositBox>.Failure("Safe deposit box not found.");
        }

        if (box.Status != BoxStatus.Rented)
        {
            return Result<SafeDepositBox>.Failure("Only a rented box can be returned.");
        }

        box.CustomerId = null;
        box.RentedFrom = null;
        box.RentedUntil = null;
        box.Status = BoxStatus.Available;
        await _boxes.UpdateAsync(box, cancellationToken);
        return Result<SafeDepositBox>.Success(box);
    }

    private async Task<Result> ValidateAsync(SafeDepositBox box, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (box.AnnualFee < 0)
        {
            return Result.Failure("Annual fee cannot be negative.");
        }

        Branch? branch = await _branches.GetByIdAsync(box.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result.Failure("Branch not found.");
        }

        IReadOnlyList<SafeDepositBox> duplicates = await _boxes.FindAsync(
            b => b.Id != excludeId && b.BranchId == box.BranchId && string.Equals(b.BoxNumber, box.BoxNumber, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("A box with this number already exists in this branch.");
        }

        return Result.Success();
    }
}
