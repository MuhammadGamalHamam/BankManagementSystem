using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IGuaranteeService
{
    Task<IReadOnlyList<BankGuarantee>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<BankGuarantee>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BankGuarantee>> CreateAsync(BankGuarantee guarantee, CancellationToken cancellationToken = default);
    Task<Result<BankGuarantee>> UpdateAsync(BankGuarantee guarantee, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BankGuarantee>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<BankGuarantee>> CallAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BankGuarantee>> ReleaseAsync(Guid id, CancellationToken cancellationToken = default);
}
