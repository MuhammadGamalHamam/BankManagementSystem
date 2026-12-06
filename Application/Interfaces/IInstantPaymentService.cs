using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IInstantPaymentService
{
    Task<IReadOnlyList<InstantPayment>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<InstantPayment>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InstantPayment>> CreateAsync(InstantPayment payment, CancellationToken cancellationToken = default);
    Task<Result<InstantPayment>> UpdateAsync(InstantPayment payment, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InstantPayment>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<InstantPayment>> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
}
