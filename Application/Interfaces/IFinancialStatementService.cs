using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IFinancialStatementService
{
    Task<IReadOnlyList<FinancialStatement>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<FinancialStatement>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<FinancialStatement>> CreateAsync(FinancialStatement statement, CancellationToken cancellationToken = default);
    Task<Result<FinancialStatement>> GenerateMonthlyAsync(int year, int month, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
