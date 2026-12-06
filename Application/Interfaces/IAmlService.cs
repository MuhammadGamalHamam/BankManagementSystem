using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IAmlService
{
    Task<IReadOnlyList<AmlAlert>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<AmlAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<AmlAlert>> CreateAsync(AmlAlert alert, CancellationToken cancellationToken = default);
    Task<Result<AmlAlert>> UpdateAsync(AmlAlert alert, CancellationToken cancellationToken = default);
    Task<int> ScanAsync(CancellationToken cancellationToken = default);
    Task<Result<AmlReport>> GenerateReportAsync(string period, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AmlReport>> ListReportsAsync(CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
