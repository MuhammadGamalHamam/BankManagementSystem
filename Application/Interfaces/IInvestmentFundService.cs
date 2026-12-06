using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IInvestmentFundService
{
    Task<IReadOnlyList<InvestmentFund>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<InvestmentFund>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InvestmentFund>> CreateAsync(InvestmentFund entity, CancellationToken cancellationToken = default);
    Task<Result<InvestmentFund>> UpdateAsync(InvestmentFund entity, CancellationToken cancellationToken = default);
    Task<Result<FundHolding>> BuyAsync(Guid customerId, Guid fundId, decimal units, decimal unitPrice, CancellationToken cancellationToken = default);
    Task<Result<FundHolding>> SellAsync(Guid holdingId, decimal units, decimal unitPrice, CancellationToken cancellationToken = default);
    Task<Result<InvestmentFund>> UpdateUnitPriceAsync(Guid fundId, decimal newPrice, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FundHolding>> ListHoldingsAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FundTransaction>> ListFundTransactionsAsync(Guid holdingId, CancellationToken cancellationToken = default);

}
