using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class FundTests
{
    private static Customer CreateCustomer()
    {
        return new Customer
        {
            CustomerType = CustomerType.Individual,
            FullName = "Test Customer",
            NationalId = "29001010101010",
            Mobile = "01000000001",
            Address = "Cairo",
            KYCStatus = KYCStatus.Verified
        };
    }

    private static InvestmentFund CreateFund(decimal unitPrice)
    {
        return new InvestmentFund
        {
            FundCode = "FND-001",
            Name = "Balanced Growth Fund",
            RiskLevel = FundRiskLevel.Medium,
            UnitPrice = unitPrice,
            Currency = "EGP",
            Status = FundStatus.Active
        };
    }

    private static (InvestmentFundService Service, Customer Customer, InvestmentFund Fund) CreateService()
    {
        List<InvestmentFund> funds = new();
        List<FundHolding> holdings = new();
        List<FundTransaction> transactions = new();
        List<Customer> customers = new() { CreateCustomer() };
        InvestmentFund fund = CreateFund(50m);
        funds.Add(fund);
        InvestmentFundService service = new(new InMemoryRepository<InvestmentFund>(funds), new InMemoryRepository<FundHolding>(holdings), new InMemoryRepository<FundTransaction>(transactions), new InMemoryCustomerRepository(customers));
        return (service, customers[0], fund);
    }

    [Fact]
    public async Task Buy_FirstPurchase_IncreasesUnitsAndHoldingValue()
    {
        (InvestmentFundService service, Customer customer, InvestmentFund fund) = CreateService();
        var result = await service.BuyAsync(customer.Id, fund.Id, 10m, 50m);
        Assert.True(result.IsSuccess);
        Assert.Equal(10m, result.Value!.Units);
        Assert.Equal(50m, result.Value.AverageCost);
        Assert.Equal(500m, result.Value.CurrentValue);
    }

    [Fact]
    public async Task Buy_SecondPurchase_UpdatesWeightedAverageCost()
    {
        (InvestmentFundService service, Customer customer, InvestmentFund fund) = CreateService();
        var first = await service.BuyAsync(customer.Id, fund.Id, 10m, 50m);
        Assert.True(first.IsSuccess);
        var second = await service.BuyAsync(customer.Id, fund.Id, 10m, 60m);
        Assert.True(second.IsSuccess);
        Assert.Equal(20m, second.Value!.Units);
        Assert.Equal(55m, second.Value.AverageCost);
        Assert.Equal(1200m, second.Value.CurrentValue);
    }

    [Fact]
    public async Task Sell_PartialHolding_DecreasesUnitsAndValue()
    {
        (InvestmentFundService service, Customer customer, InvestmentFund fund) = CreateService();
        var bought = await service.BuyAsync(customer.Id, fund.Id, 20m, 60m);
        Assert.True(bought.IsSuccess);
        Assert.Equal(1200m, bought.Value!.CurrentValue);
        var sold = await service.SellAsync(bought.Value.Id, 5m, 60m);
        Assert.True(sold.IsSuccess);
        Assert.Equal(15m, sold.Value!.Units);
        Assert.Equal(60m, sold.Value.AverageCost);
        Assert.Equal(900m, sold.Value.CurrentValue);
    }

    [Fact]
    public async Task Sell_MoreThanOwned_FailsAndLeavesHoldingUnchanged()
    {
        (InvestmentFundService service, Customer customer, InvestmentFund fund) = CreateService();
        var bought = await service.BuyAsync(customer.Id, fund.Id, 10m, 50m);
        Assert.True(bought.IsSuccess);
        var sold = await service.SellAsync(bought.Value!.Id, 15m, 50m);
        Assert.True(sold.IsFailure);
        Assert.Equal("Not enough units to sell.", sold.Error);
        Assert.Equal(10m, bought.Value.Units);
        Assert.Equal(500m, bought.Value.CurrentValue);
    }

    [Fact]
    public async Task UpdateUnitPrice_NewPrice_ChangesHoldingCurrentValue()
    {
        (InvestmentFundService service, Customer customer, InvestmentFund fund) = CreateService();
        var bought = await service.BuyAsync(customer.Id, fund.Id, 20m, 60m);
        Assert.True(bought.IsSuccess);
        Assert.Equal(1200m, bought.Value!.CurrentValue);
        var updated = await service.UpdateUnitPriceAsync(fund.Id, 70m);
        Assert.True(updated.IsSuccess);
        Assert.Equal(70m, updated.Value!.UnitPrice);
        IReadOnlyList<FundHolding> holdings = await service.ListHoldingsAsync(customer.Id);
        Assert.Single(holdings);
        Assert.Equal(20m, holdings[0].Units);
        Assert.Equal(1400m, holdings[0].CurrentValue);
    }
}
