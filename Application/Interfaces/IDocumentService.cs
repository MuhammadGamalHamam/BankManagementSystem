using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IDocumentService
{
    Task<IReadOnlyList<CustomerDocument>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerDocument>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Result<CustomerDocument>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerDocument>> CreateAsync(CustomerDocument document, CancellationToken cancellationToken = default);
    Task<Result<CustomerDocument>> VerifyAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerDocument>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
