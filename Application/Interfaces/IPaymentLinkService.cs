using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IPaymentLinkService
{
    Task<IReadOnlyList<PaymentLink>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<PaymentLink>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<PaymentLink>> CreateAsync(PaymentLink link, CancellationToken cancellationToken = default);
    Task<Result<PaymentLink>> UpdateAsync(PaymentLink link, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentLink>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<PaymentLink>> PayAsync(string linkCode, CancellationToken cancellationToken = default);
    Task<int> ExpireDueAsync(CancellationToken cancellationToken = default);
}
