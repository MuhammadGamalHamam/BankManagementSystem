using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ICustomerNoteService
{
    Task<IReadOnlyList<CustomerNote>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CustomerNote>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerNote>> CreateAsync(CustomerNote note, CancellationToken cancellationToken = default);
    Task<Result<CustomerNote>> UpdateAsync(CustomerNote note, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerNote>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<CustomerNote>> PinAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerNote>> UnpinAsync(Guid id, CancellationToken cancellationToken = default);
}
