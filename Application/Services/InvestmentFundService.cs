using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class InvestmentFundService : IInvestmentFundService
{
    private readonly IRepository<InvestmentFund> _funds;
    private readonly IRepository<FundHolding> _holdings;
    private readonly IRepository<FundTransaction> _transactions;
    private readonly ICustomerRepository _customers;

    public InvestmentFundService(IRepository<InvestmentFund> funds, IRepository<FundHolding> holdings, IRepository<FundTransaction> transactions, ICustomerRepository customers)
    {
        _funds = funds;
        _holdings = holdings;
        _transactions = transactions;
        _customers = customers;
    }

    public async Task<IReadOnlyList<InvestmentFund>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InvestmentFund> items = await _funds.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<InvestmentFund>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InvestmentFund? entity = await _funds.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<InvestmentFund>.Failure("Investment fund not found.");
        }

        return Result<InvestmentFund>.Success(entity);
    }

    public async Task<Result<InvestmentFund>> CreateAsync(InvestmentFund entity, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entity.FundCode))
        {
            return Result<InvestmentFund>.Failure("Fund code is required.");
        }

        if (string.IsNullOrWhiteSpace(entity.Name))
        {
            return Result<InvestmentFund>.Failure("Fund name is required.");
        }

        if (entity.UnitPrice <= 0)
        {
            return Result<InvestmentFund>.Failure("Unit price must be greater than zero.");
        }

        entity.Status = FundStatus.Active;
        await _funds.AddAsync(entity, cancellationToken);
        return Result<InvestmentFund>.Success(entity);
    }

    public async Task<Result<InvestmentFund>> UpdateAsync(InvestmentFund entity, CancellationToken cancellationToken = default)
    {
        InvestmentFund? existing = await _funds.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<InvestmentFund>.Failure("Investment fund not found.");
        }

        await _funds.UpdateAsync(entity, cancellationToken);
        return Result<InvestmentFund>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InvestmentFund? entity = await _funds.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Investment fund not found.");
        }

        await _funds.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _funds.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<FundHolding>> BuyAsync(Guid customerId, Guid fundId, decimal units, decimal unitPrice, CancellationToken cancellationToken = default)
    {
        InvestmentFund? fund = await _funds.GetByIdAsync(fundId, cancellationToken);
        if (fund is null)
        {
            return Result<FundHolding>.Failure("Investment fund not found.");
        }

        if (fund.Status != FundStatus.Active)
        {
            return Result<FundHolding>.Failure("Investment fund is not active.");
        }

        Customer? customer = await _customers.GetByIdAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Result<FundHolding>.Failure("Customer not found.");
        }

        IReadOnlyList<FundHolding> existing = await _holdings.FindAsync(
            h => h.CustomerId == customerId && h.FundId == fundId, cancellationToken);
        FundHolding holding = existing.Count > 0 ? existing[0] : new FundHolding
        {
            CustomerId = customerId,
            FundId = fundId,
            Units = 0,
            AverageCost = 0,
            CurrentValue = 0
        };
        try
        {
            holding.Buy(units, unitPrice);
        }
        catch (ValidationException ex)
        {
            return Result<FundHolding>.Failure(ex.Message);
        }

        if (existing.Count == 0)
        {
            await _holdings.AddAsync(holding, cancellationToken);
        }
        else
        {
            await _holdings.UpdateAsync(holding, cancellationToken);
        }

        FundTransaction transaction = new()
        {
            FundHoldingId = holding.Id,
            CustomerId = customerId,
            FundId = fundId,
            Type = FundTransactionType.Buy,
            Units = units,
            UnitPrice = unitPrice,
            Amount = units * unitPrice,
            TransactionDate = DateTime.UtcNow,
            Status = FundTransactionStatus.Completed
        };
        await _transactions.AddAsync(transaction, cancellationToken);
        return Result<FundHolding>.Success(holding);
    }

    public async Task<Result<FundHolding>> SellAsync(Guid holdingId, decimal units, decimal unitPrice, CancellationToken cancellationToken = default)
    {
        FundHolding? holding = await _holdings.GetByIdAsync(holdingId, cancellationToken);
        if (holding is null)
        {
            return Result<FundHolding>.Failure("Fund holding not found.");
        }

        try
        {
            holding.Sell(units, unitPrice);
        }
        catch (ValidationException ex)
        {
            return Result<FundHolding>.Failure(ex.Message);
        }

        await _holdings.UpdateAsync(holding, cancellationToken);
        FundTransaction transaction = new()
        {
            FundHoldingId = holding.Id,
            CustomerId = holding.CustomerId,
            FundId = holding.FundId,
            Type = FundTransactionType.Sell,
            Units = units,
            UnitPrice = unitPrice,
            Amount = units * unitPrice,
            TransactionDate = DateTime.UtcNow,
            Status = FundTransactionStatus.Completed
        };
        await _transactions.AddAsync(transaction, cancellationToken);
        return Result<FundHolding>.Success(holding);
    }

    public async Task<Result<InvestmentFund>> UpdateUnitPriceAsync(Guid fundId, decimal newPrice, CancellationToken cancellationToken = default)
    {
        InvestmentFund? fund = await _funds.GetByIdAsync(fundId, cancellationToken);
        if (fund is null)
        {
            return Result<InvestmentFund>.Failure("Investment fund not found.");
        }

        if (newPrice <= 0)
        {
            return Result<InvestmentFund>.Failure("Unit price must be greater than zero.");
        }

        fund.UnitPrice = newPrice;
        await _funds.UpdateAsync(fund, cancellationToken);
        IReadOnlyList<FundHolding> holdings = await _holdings.FindAsync(h => h.FundId == fundId, cancellationToken);
        foreach (FundHolding holding in holdings)
        {
            holding.CurrentValue = holding.Units * newPrice;
            await _holdings.UpdateAsync(holding, cancellationToken);
        }

        return Result<InvestmentFund>.Success(fund);
    }
    public async Task<IReadOnlyList<FundHolding>> ListHoldingsAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FundHolding> holdings = await _holdings.FindAsync(h => h.CustomerId == customerId, cancellationToken);
        return holdings.OrderByDescending(h => h.CurrentValue).ToList();
    }

    public async Task<IReadOnlyList<FundTransaction>> ListFundTransactionsAsync(Guid holdingId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FundTransaction> transactions = await _transactions.FindAsync(t => t.FundHoldingId == holdingId, cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

}
