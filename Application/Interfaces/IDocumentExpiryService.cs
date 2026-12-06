using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IDocumentExpiryService
{
    Task<IReadOnlyList<DocumentExpiryAlert>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<DocumentExpiryAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<DocumentExpiryAlert>> CreateAsync(DocumentExpiryAlert alert, CancellationToken cancellationToken = default);
    Task<Result<DocumentExpiryAlert>> UpdateAsync(DocumentExpiryAlert alert, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> CheckExpiringAsync(int days, CancellationToken cancellationToken = default);
    Task<Result<DocumentExpiryAlert>> MarkNotifiedAsync(Guid id, CancellationToken cancellationToken = default);
}
