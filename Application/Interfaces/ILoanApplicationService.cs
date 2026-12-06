using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ILoanApplicationService
{
    Task<IReadOnlyList<LoanApplication>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<LoanApplication>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LoanApplication>> CreateAsync(LoanApplication application, CancellationToken cancellationToken = default);
    Task<Result<LoanApplication>> UpdateAsync(LoanApplication application, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoanApplication>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<LoanApplication>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LoanApplication>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
}
