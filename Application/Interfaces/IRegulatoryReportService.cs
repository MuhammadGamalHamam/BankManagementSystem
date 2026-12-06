using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IRegulatoryReportService
{
    Task<IReadOnlyList<RegulatoryReport>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<RegulatoryReport>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<RegulatoryReport>> CreateAsync(RegulatoryReport report, CancellationToken cancellationToken = default);
    Task<Result<RegulatoryReport>> GenerateAsync(string reportCode, string period, CancellationToken cancellationToken = default);
    Task<Result<RegulatoryReport>> SubmitAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
