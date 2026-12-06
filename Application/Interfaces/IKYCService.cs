using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IKYCService
{
    Task<IReadOnlyList<KYCReview>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<KYCReview>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<KYCReview>> CreateAsync(KYCReview review, CancellationToken cancellationToken = default);
    Task<Result<KYCReview>> UpdateAsync(KYCReview review, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KYCReview>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<KYCReview>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<KYCReview>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
}
