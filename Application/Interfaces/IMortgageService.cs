using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IMortgageService
{
    Task<IReadOnlyList<Mortgage>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<Mortgage>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Mortgage>> CreateAsync(Mortgage entity, CancellationToken cancellationToken = default);
    Task<Result<Mortgage>> UpdateAsync(Mortgage entity, CancellationToken cancellationToken = default);
    Task<Result<Mortgage>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Mortgage>> ApplyPaymentAsync(Guid id, decimal amount, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MortgagePayment>> ListPaymentsAsync(Guid mortgageId, CancellationToken cancellationToken = default);

}
