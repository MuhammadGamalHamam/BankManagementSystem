using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IAuditService
{
    Task<AuditLog> LogAsync(string userName, string action, string entityName, string? entityId, string details, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> ListTodayAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> ListByUserAsync(string userName, CancellationToken cancellationToken = default);
    Task<(bool IsValid, int CheckedCount, Guid? BrokenAtId)> VerifyChainAsync(CancellationToken cancellationToken = default);
}
