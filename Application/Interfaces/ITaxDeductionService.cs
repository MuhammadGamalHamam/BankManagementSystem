using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ITaxDeductionService
{
    Task<IReadOnlyList<TaxDeduction>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<TaxDeduction>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<TaxDeduction>> CreateAsync(TaxDeduction taxDeduction, CancellationToken cancellationToken = default);
    Task<Result<TaxDeduction>> UpdateAsync(TaxDeduction taxDeduction, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaxDeduction>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<TaxDeduction>> RefundAsync(Guid id, CancellationToken cancellationToken = default);
}
