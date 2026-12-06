using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<Customer>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken = default);
    Task<Result<Customer>> UpdateAsync(Customer customer, CancellationToken cancellationToken = default);
    Task<Result<Customer>> VerifyKycAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Customer>> RejectKycAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
