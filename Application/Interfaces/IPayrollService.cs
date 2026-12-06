using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IPayrollService
{
    Task<IReadOnlyList<Payroll>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<Payroll>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payroll>> ListByMonthAsync(string month, CancellationToken cancellationToken = default);
    Task<(decimal TotalBase, decimal TotalBonus, decimal TotalDeductions, decimal TotalNet, int Count, int PaidCount)> TotalsByMonthAsync(string month, CancellationToken cancellationToken = default);
    Task<Result<Payroll>> CreateAsync(Payroll payroll, CancellationToken cancellationToken = default);
    Task<Result<Payroll>> UpdateAsync(Payroll payroll, CancellationToken cancellationToken = default);
    Task<Result<Payroll>> PayAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
