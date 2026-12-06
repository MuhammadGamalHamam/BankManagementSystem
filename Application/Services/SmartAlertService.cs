using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class SmartAlertService : ISmartAlertService
{
    private readonly IRepository<SmartAlert> _alerts;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<LoanPayment> _loanPayments;
    private readonly IRepository<Loan> _loans;
    private readonly IRepository<TermDeposit> _termDeposits;

    public SmartAlertService(IRepository<SmartAlert> alerts, IAccountRepository accounts, IRepository<LoanPayment> loanPayments, IRepository<Loan> loans, IRepository<TermDeposit> termDeposits)
    {
        _alerts = alerts;
        _accounts = accounts;
        _loanPayments = loanPayments;
        _loans = loans;
        _termDeposits = termDeposits;
    }

    public async Task<IReadOnlyList<SmartAlert>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SmartAlert> alerts = await _alerts.GetAllAsync(cancellationToken);
        return alerts.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public async Task<Result<SmartAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SmartAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<SmartAlert>.Failure("Smart alert not found.");
        }

        return Result<SmartAlert>.Success(alert);
    }

    public async Task<Result<SmartAlert>> CreateAsync(SmartAlert alert, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(alert.Message))
        {
            return Result<SmartAlert>.Failure("Message is required.");
        }

        if (alert.TriggerValue < 0)
        {
            return Result<SmartAlert>.Failure("Trigger value cannot be negative.");
        }

        await _alerts.AddAsync(alert, cancellationToken);
        return Result<SmartAlert>.Success(alert);
    }

    public async Task<int> GenerateDueAlertsAsync(CancellationToken cancellationToken = default)
    {
        DateTime today = DateTime.Today;
        int created = 0;
        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        foreach (Account account in accounts)
        {
            if (account.Balance.Amount >= 100m)
            {
                continue;
            }

            if (await HasUnreadAlertAsync(account.CustomerId, SmartAlertType.LowBalance, account.Id, cancellationToken))
            {
                continue;
            }

            await _alerts.AddAsync(new SmartAlert
            {
                CustomerId = account.CustomerId,
                AccountId = account.Id,
                AlertType = SmartAlertType.LowBalance,
                Message = "Your balance is below 100 EGP.",
                TriggerValue = account.Balance.Amount,
                IsRead = false
            }, cancellationToken);
            created++;
        }

        IReadOnlyList<LoanPayment> duePayments = await _loanPayments.FindAsync(
            p => p.Status == LoanPaymentStatus.Pending && p.DueDate.Date >= today && p.DueDate.Date <= today.AddDays(3), cancellationToken);
        foreach (LoanPayment payment in duePayments)
        {
            Loan? loan = await _loans.GetByIdAsync(payment.LoanId, cancellationToken);
            if (loan is null)
            {
                continue;
            }

            if (await HasUnreadAlertAsync(loan.CustomerId, SmartAlertType.InstallmentDue, null, cancellationToken))
            {
                continue;
            }

            await _alerts.AddAsync(new SmartAlert
            {
                CustomerId = loan.CustomerId,
                AccountId = loan.AccountId,
                AlertType = SmartAlertType.InstallmentDue,
                Message = "Your loan installment is due in 3 days.",
                TriggerValue = payment.Amount,
                IsRead = false
            }, cancellationToken);
            created++;
        }

        IReadOnlyList<TermDeposit> maturing = await _termDeposits.FindAsync(
            d => d.Status == TermDepositStatus.Active && d.MaturityDate.Date >= today && d.MaturityDate.Date <= today.AddDays(7), cancellationToken);
        foreach (TermDeposit deposit in maturing)
        {
            Account? account = await _accounts.GetByIdAsync(deposit.AccountId, cancellationToken);
            if (account is null)
            {
                continue;
            }

            if (await HasUnreadAlertAsync(account.CustomerId, SmartAlertType.DepositMaturing, account.Id, cancellationToken))
            {
                continue;
            }

            await _alerts.AddAsync(new SmartAlert
            {
                CustomerId = account.CustomerId,
                AccountId = account.Id,
                AlertType = SmartAlertType.DepositMaturing,
                Message = "Your term deposit matures in 7 days.",
                TriggerValue = deposit.MaturityAmount,
                IsRead = false
            }, cancellationToken);
            created++;
        }

        return created;
    }

    public async Task<Result> MarkReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SmartAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result.Failure("Smart alert not found.");
        }

        alert.IsRead = true;
        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SmartAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result.Failure("Smart alert not found.");
        }

        await _alerts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _alerts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<bool> HasUnreadAlertAsync(Guid customerId, SmartAlertType alertType, Guid? accountId, CancellationToken cancellationToken)
    {
        IReadOnlyList<SmartAlert> existing = await _alerts.FindAsync(
            a => !a.IsRead && a.CustomerId == customerId && a.AlertType == alertType && a.AccountId == accountId, cancellationToken);
        return existing.Count > 0;
    }
}
