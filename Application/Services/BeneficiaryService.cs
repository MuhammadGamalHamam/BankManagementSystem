using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class BeneficiaryService : IBeneficiaryService
{
    private readonly IRepository<Beneficiary> _beneficiaries;

    public BeneficiaryService(IRepository<Beneficiary> beneficiaries)
    {
        _beneficiaries = beneficiaries;
    }

    public async Task<IReadOnlyList<Beneficiary>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaries.GetAllAsync(cancellationToken);
        return beneficiaries.OrderBy(b => b.Name).ToList();
    }

    public async Task<IReadOnlyList<Beneficiary>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaries.FindAsync(b => b.CustomerId == customerId, cancellationToken);
        return beneficiaries.OrderBy(b => b.Name).ToList();
    }

    public async Task<Result<Beneficiary>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Beneficiary? beneficiary = await _beneficiaries.GetByIdAsync(id, cancellationToken);
        if (beneficiary is null)
        {
            return Result<Beneficiary>.Failure("Beneficiary not found.");
        }

        return Result<Beneficiary>.Success(beneficiary);
    }

    public async Task<Result<Beneficiary>> CreateAsync(Beneficiary beneficiary, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(beneficiary.Name))
        {
            return Result<Beneficiary>.Failure("Beneficiary name is required.");
        }

        if (string.IsNullOrWhiteSpace(beneficiary.AccountNumber))
        {
            return Result<Beneficiary>.Failure("Beneficiary account number is required.");
        }

        await _beneficiaries.AddAsync(beneficiary, cancellationToken);
        return Result<Beneficiary>.Success(beneficiary);
    }

    public async Task<Result<Beneficiary>> UpdateAsync(Beneficiary beneficiary, CancellationToken cancellationToken = default)
    {
        Beneficiary? existing = await _beneficiaries.GetByIdAsync(beneficiary.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Beneficiary>.Failure("Beneficiary not found.");
        }

        if (string.IsNullOrWhiteSpace(beneficiary.Name))
        {
            return Result<Beneficiary>.Failure("Beneficiary name is required.");
        }

        if (string.IsNullOrWhiteSpace(beneficiary.AccountNumber))
        {
            return Result<Beneficiary>.Failure("Beneficiary account number is required.");
        }

        await _beneficiaries.UpdateAsync(beneficiary, cancellationToken);
        return Result<Beneficiary>.Success(beneficiary);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Beneficiary? beneficiary = await _beneficiaries.GetByIdAsync(id, cancellationToken);
        if (beneficiary is null)
        {
            return Result.Failure("Beneficiary not found.");
        }

        await _beneficiaries.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _beneficiaries.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
