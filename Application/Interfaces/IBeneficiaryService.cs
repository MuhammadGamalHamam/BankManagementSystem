using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IBeneficiaryService
{
    Task<IReadOnlyList<Beneficiary>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Beneficiary>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Result<Beneficiary>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Beneficiary>> CreateAsync(Beneficiary beneficiary, CancellationToken cancellationToken = default);
    Task<Result<Beneficiary>> UpdateAsync(Beneficiary beneficiary, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
