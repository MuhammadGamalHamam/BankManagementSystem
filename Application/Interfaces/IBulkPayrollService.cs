using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IBulkPayrollService
{
    Task<IReadOnlyList<BulkPayrollBatch>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<BulkPayrollBatch>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BulkPayrollBatch>> CreateAsync(BulkPayrollBatch batch, CancellationToken cancellationToken = default);
    Task<Result<BulkPayrollBatch>> UpdateAsync(BulkPayrollBatch batch, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BulkPayrollBatch>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<BulkPayrollBatch>> ProcessAsync(Guid batchId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BulkPayrollItem>> ListItemsAsync(Guid batchId, CancellationToken cancellationToken = default);
    Task<Result<BulkPayrollItem>> CreateItemAsync(BulkPayrollItem item, CancellationToken cancellationToken = default);
    Task<Result> DeleteItemAsync(Guid itemId, CancellationToken cancellationToken = default);
}
