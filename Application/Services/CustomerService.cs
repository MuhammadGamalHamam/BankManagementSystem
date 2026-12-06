using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customers;

    public CustomerService(ICustomerRepository customers)
    {
        _customers = customers;
    }

    public async Task<IReadOnlyList<Customer>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Customer> customers = await _customers.GetAllAsync(cancellationToken);
        return customers.OrderBy(c => c.FullName).ToList();
    }

    public async Task<IReadOnlyList<Customer>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Customer> customers = await _customers.SearchAsync(term, cancellationToken);
        return customers.OrderBy(c => c.FullName).ToList();
    }

    public async Task<Result<Customer>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(id, cancellationToken);
        if (customer is null)
        {
            return Result<Customer>.Failure("Customer not found.");
        }

        return Result<Customer>.Success(customer);
    }

    public async Task<Result<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(customer, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Customer>.Failure(validation.Error!);
        }

        await _customers.AddAsync(customer, cancellationToken);
        return Result<Customer>.Success(customer);
    }

    public async Task<Result<Customer>> UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        Customer? existing = await _customers.GetByIdAsync(customer.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Customer>.Failure("Customer not found.");
        }

        Result validation = await ValidateAsync(customer, customer.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Customer>.Failure(validation.Error!);
        }

        await _customers.UpdateAsync(customer, cancellationToken);
        return Result<Customer>.Success(customer);
    }

    public async Task<Result<Customer>> VerifyKycAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(id, cancellationToken);
        if (customer is null)
        {
            return Result<Customer>.Failure("Customer not found.");
        }

        customer.KYCStatus = KYCStatus.Verified;
        await _customers.UpdateAsync(customer, cancellationToken);
        return Result<Customer>.Success(customer);
    }

    public async Task<Result<Customer>> RejectKycAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(id, cancellationToken);
        if (customer is null)
        {
            return Result<Customer>.Failure("Customer not found.");
        }

        customer.KYCStatus = KYCStatus.Rejected;
        await _customers.UpdateAsync(customer, cancellationToken);
        return Result<Customer>.Success(customer);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(id, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        await _customers.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _customers.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(Customer customer, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(customer.NationalId))
        {
            return Result.Failure("National ID is required.");
        }

        if (string.IsNullOrWhiteSpace(customer.Mobile))
        {
            return Result.Failure("Mobile number is required.");
        }

        Customer? byNationalId = await _customers.GetByNationalIdAsync(customer.NationalId, cancellationToken);
        if (byNationalId is not null && byNationalId.Id != excludeId)
        {
            return Result.Failure("National ID already exists.");
        }

        IReadOnlyList<Customer> byMobile = await _customers.FindAsync(
            c => c.Id != excludeId && string.Equals(c.Mobile, customer.Mobile, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (byMobile.Count > 0)
        {
            return Result.Failure("Mobile number already exists.");
        }

        return Result.Success();
    }
}
