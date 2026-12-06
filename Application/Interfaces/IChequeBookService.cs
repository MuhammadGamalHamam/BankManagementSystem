using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IChequeBookService
{
    Task<IReadOnlyList<ChequeBook>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ChequeBook>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ChequeBook>> CreateAsync(ChequeBook chequeBook, CancellationToken cancellationToken = default);
    Task<Result<ChequeBook>> UpdateAsync(ChequeBook chequeBook, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ChequeBook>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<ChequeBook>> ActivateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ChequeBook>> MarkExhaustedAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ChequeBook>> CancelAsync(Guid id, CancellationToken cancellationToken = default);
}
