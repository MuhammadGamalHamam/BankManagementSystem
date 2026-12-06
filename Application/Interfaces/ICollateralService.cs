using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ICollateralService
{
    Task<IReadOnlyList<LoanCollateral>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<LoanCollateral>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LoanCollateral>> CreateAsync(LoanCollateral collateral, CancellationToken cancellationToken = default);
    Task<Result<LoanCollateral>> UpdateAsync(LoanCollateral collateral, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoanCollateral>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<LoanCollateral>> ReleaseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LoanCollateral>> SeizeAsync(Guid id, CancellationToken cancellationToken = default);
}
