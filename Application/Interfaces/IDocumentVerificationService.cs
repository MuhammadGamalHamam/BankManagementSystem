using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IDocumentVerificationService
{
    Task<IReadOnlyList<DocumentVerification>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<DocumentVerification>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<DocumentVerification>> CreateAsync(DocumentVerification verification, CancellationToken cancellationToken = default);
    Task<Result<DocumentVerification>> UpdateAsync(DocumentVerification verification, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DocumentVerification>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<DocumentVerification>> VerifyAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<DocumentVerification>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
}
