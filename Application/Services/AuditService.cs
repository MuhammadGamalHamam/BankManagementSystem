using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class AuditService : IAuditService
{
    private readonly IRepository<AuditLog> _logs;

    public AuditService(IRepository<AuditLog> logs)
    {
        _logs = logs;
    }

    private static string ComputeHash(string previousHash, string userName, string action, string entityName, string? entityId, string details, DateTime timestamp)
    {
        string payload = previousHash + userName + action + entityName + (entityId ?? string.Empty) + details + timestamp.ToString("o", CultureInfo.InvariantCulture);
        byte[] bytes = Encoding.UTF8.GetBytes(payload);
        byte[] hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public async Task<AuditLog> LogAsync(string userName, string action, string entityName, string? entityId, string details, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AuditLog> existing = await _logs.GetAllAsync(cancellationToken);
        AuditLog? last = existing.OrderByDescending(l => l.Timestamp).FirstOrDefault();
        string previousHash = last?.Hash ?? string.Empty;
        AuditLog log = new()
        {
            UserName = userName,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details,
            Timestamp = DateTime.UtcNow
        };
        log.PreviousHash = previousHash;
        log.Hash = ComputeHash(previousHash, userName, action, entityName, entityId, details, log.Timestamp);
        await _logs.AddAsync(log, cancellationToken);
        return log;
    }

    public async Task<(bool IsValid, int CheckedCount, Guid? BrokenAtId)> VerifyChainAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AuditLog> logs = await _logs.GetAllAsync(cancellationToken);
        List<AuditLog> ordered = logs.OrderBy(l => l.Timestamp).ThenBy(l => l.Id).ToList();
        string expectedPrevious = string.Empty;
        int checkedCount = 0;
        foreach (AuditLog log in ordered)
        {
            if (string.IsNullOrEmpty(log.Hash))
            {
                continue;
            }

            if ((log.PreviousHash ?? string.Empty) != expectedPrevious)
            {
                return (false, checkedCount, log.Id);
            }

            string recomputed = ComputeHash(log.PreviousHash ?? string.Empty, log.UserName, log.Action, log.EntityName, log.EntityId, log.Details, log.Timestamp);
            if (!string.Equals(recomputed, log.Hash, StringComparison.Ordinal))
            {
                return (false, checkedCount, log.Id);
            }

            expectedPrevious = log.Hash;
            checkedCount++;
        }

        return (true, checkedCount, null);
    }

    public async Task<IReadOnlyList<AuditLog>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AuditLog> logs = await _logs.GetAllAsync(cancellationToken);
        return logs.OrderByDescending(l => l.Timestamp).ToList();
    }

    public async Task<IReadOnlyList<AuditLog>> ListTodayAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AuditLog> logs = await _logs.FindAsync(l => l.Timestamp.Date == DateTime.Today, cancellationToken);
        return logs.OrderByDescending(l => l.Timestamp).ToList();
    }

    public async Task<IReadOnlyList<AuditLog>> ListByUserAsync(string userName, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AuditLog> logs = await _logs.FindAsync(l => string.Equals(l.UserName, userName, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return logs.OrderByDescending(l => l.Timestamp).ToList();
    }
}
