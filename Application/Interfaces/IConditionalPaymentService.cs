using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IConditionalPaymentService
{
    Task<IReadOnlyList<ConditionalScheduledPayment>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ConditionalScheduledPayment>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ConditionalScheduledPayment>> CreateAsync(ConditionalScheduledPayment entity, CancellationToken cancellationToken = default);
    Task<Result<ConditionalScheduledPayment>> UpdateAsync(ConditionalScheduledPayment entity, CancellationToken cancellationToken = default);
    Task<int> ExecuteDueAsync(CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
