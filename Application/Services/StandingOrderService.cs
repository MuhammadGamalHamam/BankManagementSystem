using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class StandingOrderService : IStandingOrderService
{
    private readonly IRepository<StandingOrder> _orders;
    private readonly IRepository<Beneficiary> _beneficiaries;
    private readonly IAccountRepository _accounts;

    public StandingOrderService(IRepository<StandingOrder> orders, IRepository<Beneficiary> beneficiaries, IAccountRepository accounts)
    {
        _orders = orders;
        _beneficiaries = beneficiaries;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<StandingOrder>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<StandingOrder> orders = await _orders.GetAllAsync(cancellationToken);
        return orders.OrderBy(o => o.NextRunDate).ToList();
    }

    public async Task<Result<StandingOrder>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        StandingOrder? order = await _orders.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return Result<StandingOrder>.Failure("Standing order not found.");
        }

        return Result<StandingOrder>.Success(order);
    }

    public async Task<Result<StandingOrder>> CreateAsync(StandingOrder order, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(order, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<StandingOrder>.Failure(validation.Error!);
        }

        await _orders.AddAsync(order, cancellationToken);
        return Result<StandingOrder>.Success(order);
    }

    public async Task<Result<StandingOrder>> UpdateAsync(StandingOrder order, CancellationToken cancellationToken = default)
    {
        StandingOrder? existing = await _orders.GetByIdAsync(order.Id, cancellationToken);
        if (existing is null)
        {
            return Result<StandingOrder>.Failure("Standing order not found.");
        }

        Result validation = await ValidateAsync(order, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<StandingOrder>.Failure(validation.Error!);
        }

        await _orders.UpdateAsync(order, cancellationToken);
        return Result<StandingOrder>.Success(order);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        StandingOrder? order = await _orders.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return Result.Failure("Standing order not found.");
        }

        await _orders.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _orders.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(StandingOrder order, CancellationToken cancellationToken)
    {
        if (order.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (order.NextRunDate.Date < DateTime.Today)
        {
            return Result.Failure("Next run date cannot be in the past.");
        }

        Account? account = await _accounts.GetByIdAsync(order.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        Beneficiary? beneficiary = await _beneficiaries.GetByIdAsync(order.BeneficiaryId, cancellationToken);
        if (beneficiary is null)
        {
            return Result.Failure("Beneficiary not found.");
        }

        return Result.Success();
    }
}
