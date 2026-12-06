using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IRestructureService
{
    Task<IReadOnlyList<LoanRestructure>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<LoanRestructure>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LoanRestructure>> CreateAsync(LoanRestructure restructure, CancellationToken cancellationToken = default);
    Task<Result<LoanRestructure>> UpdateAsync(LoanRestructure restructure, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoanRestructure>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<LoanRestructure>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LoanRestructure>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
}
