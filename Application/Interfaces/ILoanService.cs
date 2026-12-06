using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ILoanService
{
    Task<IReadOnlyList<Loan>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<Loan>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Loan>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoanPayment>> ListOverdueAsync(CancellationToken cancellationToken = default);
    Task<Result<Loan>> ApplyAsync(Loan loan, CancellationToken cancellationToken = default);
    Task<Result<Loan>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Loan>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LoanPayment>> PayInstallmentAsync(Guid loanPaymentId, decimal amount, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
