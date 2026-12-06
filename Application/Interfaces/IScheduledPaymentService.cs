using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IScheduledPaymentService
{
    Task<IReadOnlyList<ScheduledPayment>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ScheduledPayment>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ScheduledPayment>> CreateAsync(ScheduledPayment payment, CancellationToken cancellationToken = default);
    Task<Result<ScheduledPayment>> UpdateAsync(ScheduledPayment payment, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ScheduledPayment>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<ScheduledPayment>> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ScheduledPayment>> CancelAsync(Guid id, CancellationToken cancellationToken = default);
}
