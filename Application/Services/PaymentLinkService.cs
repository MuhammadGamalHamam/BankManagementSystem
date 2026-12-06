using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class PaymentLinkService : IPaymentLinkService
{
    private readonly IRepository<PaymentLink> _links;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Transaction> _transactions;

    public PaymentLinkService(IRepository<PaymentLink> links, IRepository<Account> accounts, IRepository<Transaction> transactions)
    {
        _links = links;
        _accounts = accounts;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<PaymentLink>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PaymentLink> links = await _links.GetAllAsync(cancellationToken);
        return links.OrderByDescending(l => l.ExpiryDate).ToList();
    }

    public async Task<Result<PaymentLink>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        PaymentLink? link = await _links.GetByIdAsync(id, cancellationToken);
        if (link is null)
        {
            return Result<PaymentLink>.Failure("Payment link not found.");
        }

        return Result<PaymentLink>.Success(link);
    }

    public async Task<Result<PaymentLink>> CreateAsync(PaymentLink link, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(link, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<PaymentLink>.Failure(validation.Error!);
        }

        link.Status = PaymentLinkStatus.Active;
        await _links.AddAsync(link, cancellationToken);
        return Result<PaymentLink>.Success(link);
    }

    public async Task<Result<PaymentLink>> UpdateAsync(PaymentLink link, CancellationToken cancellationToken = default)
    {
        PaymentLink? existing = await _links.GetByIdAsync(link.Id, cancellationToken);
        if (existing is null)
        {
            return Result<PaymentLink>.Failure("Payment link not found.");
        }

        Result validation = await ValidateAsync(link, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<PaymentLink>.Failure(validation.Error!);
        }

        await _links.UpdateAsync(link, cancellationToken);
        return Result<PaymentLink>.Success(link);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        PaymentLink? link = await _links.GetByIdAsync(id, cancellationToken);
        if (link is null)
        {
            return Result.Failure("Payment link not found.");
        }

        await _links.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _links.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<PaymentLink>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<PaymentLink> links = await _links.FindAsync(
            l => l.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                || l.LinkCode.Contains(term, StringComparison.OrdinalIgnoreCase)
                || l.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return links.OrderByDescending(l => l.ExpiryDate).ToList();
    }

    public async Task<Result<PaymentLink>> PayAsync(string linkCode, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PaymentLink> links = await _links.FindAsync(
            l => l.LinkCode.Equals(linkCode, StringComparison.OrdinalIgnoreCase), cancellationToken);
        PaymentLink? link = links.FirstOrDefault();
        if (link is null)
        {
            return Result<PaymentLink>.Failure("Payment link not found.");
        }

        if (link.Status != PaymentLinkStatus.Active)
        {
            return Result<PaymentLink>.Failure("Only an active payment link can be paid.");
        }

        if (DateTime.UtcNow > link.ExpiryDate)
        {
            link.Status = PaymentLinkStatus.Expired;
            await _links.UpdateAsync(link, cancellationToken);
            return Result<PaymentLink>.Failure("Payment link has expired.");
        }

        Account? account = await _accounts.GetByIdAsync(link.AccountId, cancellationToken);
        if (account is null || account.Status != AccountStatus.Active)
        {
            return Result<PaymentLink>.Failure("Account not found or not active.");
        }

        Transaction transaction;
        try
        {
            transaction = account.Deposit(new Money(link.Amount, account.Currency), TransactionType.Deposit);
        }
        catch (ValidationException ex)
        {
            return Result<PaymentLink>.Failure(ex.Message);
        }

        transaction.Reference = link.LinkCode;
        transaction.Description = "Payment link paid: " + link.Title;
        await _transactions.AddAsync(transaction, cancellationToken);
        AppEvents.RaiseTransactionPosted(transaction);

        await _accounts.UpdateAsync(account, cancellationToken);

        try
        {
            link.MarkPaid();
        }
        catch (ValidationException ex)
        {
            return Result<PaymentLink>.Failure(ex.Message);
        }

        await _links.UpdateAsync(link, cancellationToken);
        return Result<PaymentLink>.Success(link);
    }

    public async Task<int> ExpireDueAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PaymentLink> due = await _links.FindAsync(
            l => l.Status == PaymentLinkStatus.Active && l.ExpiryDate < DateTime.UtcNow, cancellationToken);
        foreach (PaymentLink link in due)
        {
            link.Status = PaymentLinkStatus.Expired;
            await _links.UpdateAsync(link, cancellationToken);
        }

        return due.Count;
    }

    private async Task<Result> ValidateAsync(PaymentLink link, CancellationToken cancellationToken)
    {
        if (link.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(link.Title))
        {
            return Result.Failure("Title is required.");
        }

        if (string.IsNullOrWhiteSpace(link.LinkCode))
        {
            return Result.Failure("Link code is required.");
        }

        Account? account = await _accounts.GetByIdAsync(link.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        IReadOnlyList<PaymentLink> sameCode = await _links.FindAsync(
            l => l.LinkCode.Equals(link.LinkCode, StringComparison.OrdinalIgnoreCase) && l.Id != link.Id, cancellationToken);
        if (sameCode.Count > 0)
        {
            return Result.Failure("Link code already exists.");
        }

        return Result.Success();
    }
}
