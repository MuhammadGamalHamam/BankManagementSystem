using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ISmsLogService
{
    Task<IReadOnlyList<SmsLog>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<SmsLog>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SmsLog>> CreateAsync(SmsLog smsLog, CancellationToken cancellationToken = default);
    Task<Result<SmsLog>> UpdateAsync(SmsLog smsLog, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SmsLog>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<SmsLog>> MarkDeliveredAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SmsLog>> MarkFailedAsync(Guid id, CancellationToken cancellationToken = default);
}
