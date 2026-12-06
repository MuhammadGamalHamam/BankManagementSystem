using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class BulkPayrollService : IBulkPayrollService
{
    private readonly IRepository<BulkPayrollBatch> _batches;
    private readonly IRepository<BulkPayrollItem> _items;
    private readonly IRepository<Account> _accounts;
    private readonly IRepository<Transaction> _transactions;
    private readonly IRepository<Branch> _branches;

    public BulkPayrollService(IRepository<BulkPayrollBatch> batches, IRepository<BulkPayrollItem> items, IRepository<Account> accounts, IRepository<Transaction> transactions, IRepository<Branch> branches)
    {
        _batches = batches;
        _items = items;
        _accounts = accounts;
        _transactions = transactions;
        _branches = branches;
    }

    public async Task<IReadOnlyList<BulkPayrollBatch>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BulkPayrollBatch> batches = await _batches.GetAllAsync(cancellationToken);
        return batches.OrderByDescending(b => b.PayDate).ToList();
    }

    public async Task<Result<BulkPayrollBatch>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BulkPayrollBatch? batch = await _batches.GetByIdAsync(id, cancellationToken);
        if (batch is null)
        {
            return Result<BulkPayrollBatch>.Failure("Payroll batch not found.");
        }

        return Result<BulkPayrollBatch>.Success(batch);
    }

    public async Task<Result<BulkPayrollBatch>> CreateAsync(BulkPayrollBatch batch, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateBatchAsync(batch, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<BulkPayrollBatch>.Failure(validation.Error!);
        }

        batch.Status = BulkPayrollStatus.Pending;
        await _batches.AddAsync(batch, cancellationToken);
        return Result<BulkPayrollBatch>.Success(batch);
    }

    public async Task<Result<BulkPayrollBatch>> UpdateAsync(BulkPayrollBatch batch, CancellationToken cancellationToken = default)
    {
        BulkPayrollBatch? existing = await _batches.GetByIdAsync(batch.Id, cancellationToken);
        if (existing is null)
        {
            return Result<BulkPayrollBatch>.Failure("Payroll batch not found.");
        }

        Result validation = await ValidateBatchAsync(batch, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<BulkPayrollBatch>.Failure(validation.Error!);
        }

        await _batches.UpdateAsync(batch, cancellationToken);
        return Result<BulkPayrollBatch>.Success(batch);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BulkPayrollBatch? batch = await _batches.GetByIdAsync(id, cancellationToken);
        if (batch is null)
        {
            return Result.Failure("Payroll batch not found.");
        }

        await _batches.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _batches.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<BulkPayrollBatch>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<BulkPayrollBatch> batches = await _batches.FindAsync(
            b => b.CompanyName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || b.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return batches.OrderByDescending(b => b.PayDate).ToList();
    }

    public async Task<Result<BulkPayrollBatch>> ProcessAsync(Guid batchId, CancellationToken cancellationToken = default)
    {
        BulkPayrollBatch? batch = await _batches.GetByIdAsync(batchId, cancellationToken);
        if (batch is null)
        {
            return Result<BulkPayrollBatch>.Failure("Payroll batch not found.");
        }

        if (batch.Status != BulkPayrollStatus.Pending && batch.Status != BulkPayrollStatus.Processing)
        {
            return Result<BulkPayrollBatch>.Failure("Only a pending or processing payroll batch can be processed.");
        }

        batch.Status = BulkPayrollStatus.Processing;
        await _batches.UpdateAsync(batch, cancellationToken);

        IReadOnlyList<BulkPayrollItem> pendingItems = await _items.FindAsync(
            i => i.BatchId == batchId && i.Status == BulkPayrollItemStatus.Pending, cancellationToken);
        IReadOnlyList<BulkPayrollItem> paidItems = await _items.FindAsync(
            i => i.BatchId == batchId && i.Status == BulkPayrollItemStatus.Paid, cancellationToken);
        decimal remaining = batch.TotalAmount - paidItems.Sum(i => i.Amount);

        foreach (BulkPayrollItem item in pendingItems)
        {
            Account? account = await _accounts.GetByIdAsync(item.AccountId, cancellationToken);
            if (account is null)
            {
                item.FailureReason = "Account not found.";
                item.Status = BulkPayrollItemStatus.Failed;
                await _items.UpdateAsync(item, cancellationToken);
                continue;
            }

            if (item.Amount > remaining)
            {
                item.FailureReason = "Insufficient batch funds.";
                item.Status = BulkPayrollItemStatus.Failed;
                await _items.UpdateAsync(item, cancellationToken);
                continue;
            }

            Transaction transaction;
            try
            {
                transaction = account.Deposit(new Money(item.Amount, account.Currency), TransactionType.TransferIn);
            }
            catch (ValidationException ex)
            {
                item.FailureReason = ex.Message;
                item.Status = BulkPayrollItemStatus.Failed;
                await _items.UpdateAsync(item, cancellationToken);
                continue;
            }

            transaction.Description = "Bulk payroll salary from " + batch.CompanyName;
            await _transactions.AddAsync(transaction, cancellationToken);
            AppEvents.RaiseTransactionPosted(transaction);

            await _accounts.UpdateAsync(account, cancellationToken);

            remaining -= item.Amount;
            item.Status = BulkPayrollItemStatus.Paid;
            item.FailureReason = null;
            await _items.UpdateAsync(item, cancellationToken);
        }

        batch.Status = BulkPayrollStatus.Completed;
        await _batches.UpdateAsync(batch, cancellationToken);
        return Result<BulkPayrollBatch>.Success(batch);
    }

    public async Task<IReadOnlyList<BulkPayrollItem>> ListItemsAsync(Guid batchId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BulkPayrollItem> items = await _items.FindAsync(i => i.BatchId == batchId, cancellationToken);
        return items.OrderByDescending(i => i.Amount).ToList();
    }

    public async Task<Result<BulkPayrollItem>> CreateItemAsync(BulkPayrollItem item, CancellationToken cancellationToken = default)
    {
        BulkPayrollBatch? batch = await _batches.GetByIdAsync(item.BatchId, cancellationToken);
        if (batch is null)
        {
            return Result<BulkPayrollItem>.Failure("Payroll batch not found.");
        }

        if (item.Amount <= 0)
        {
            return Result<BulkPayrollItem>.Failure("Amount must be greater than zero.");
        }

        Account? account = await _accounts.GetByIdAsync(item.AccountId, cancellationToken);
        if (account is null)
        {
            return Result<BulkPayrollItem>.Failure("Account not found.");
        }

        item.Status = BulkPayrollItemStatus.Pending;
        await _items.AddAsync(item, cancellationToken);
        return Result<BulkPayrollItem>.Success(item);
    }

    public async Task<Result> DeleteItemAsync(Guid itemId, CancellationToken cancellationToken = default)
    {
        BulkPayrollItem? item = await _items.GetByIdAsync(itemId, cancellationToken);
        if (item is null)
        {
            return Result.Failure("Payroll item not found.");
        }

        await _items.DeleteAsync(itemId, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateBatchAsync(BulkPayrollBatch batch, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(batch.CompanyName))
        {
            return Result.Failure("Company name is required.");
        }

        if (batch.TotalAmount <= 0)
        {
            return Result.Failure("Total amount must be greater than zero.");
        }

        if (batch.EmployeeCount < 0)
        {
            return Result.Failure("Employee count cannot be negative.");
        }

        Branch? branch = await _branches.GetByIdAsync(batch.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result.Failure("Branch not found.");
        }

        return Result.Success();
    }
}
