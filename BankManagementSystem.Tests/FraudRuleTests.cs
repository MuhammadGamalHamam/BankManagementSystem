using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class FraudRuleTests
{
    private static FraudRule CreateAmountRule(decimal threshold, int riskScore, FraudRuleAction action, bool isActive)
    {
        return new FraudRule
        {
            RuleCode = "FR-0001",
            Name = "Large amount rule",
            RuleType = FraudRuleType.AmountThreshold,
            ThresholdValue = threshold,
            RiskScore = riskScore,
            IsActive = isActive,
            Action = action
        };
    }

    private static (FraudRuleService Service, List<FraudRuleEvaluation> Evaluations) CreateService(FraudRule rule)
    {
        List<FraudRule> rules = new() { rule };
        List<FraudRuleEvaluation> evaluations = new();
        List<Transaction> transactions = new();
        FraudRuleService service = new(new InMemoryRepository<FraudRule>(rules), new InMemoryRepository<FraudRuleEvaluation>(evaluations), new InMemoryRepository<Transaction>(transactions));
        return (service, evaluations);
    }

    [Fact]
    public async Task Evaluate_AmountOverThreshold_TriggersRuleAndAddsScore()
    {
        FraudRule rule = CreateAmountRule(10000m, 50, FraudRuleAction.AlertOnly, true);
        (FraudRuleService service, List<FraudRuleEvaluation> evaluations) = CreateService(rule);
        Guid accountId = Guid.NewGuid();
        (int score, bool shouldBlock) = await service.EvaluateAsync(accountId, 15000m, TransactionType.Withdrawal);
        Assert.Equal(50, score);
        Assert.False(shouldBlock);
        Assert.Single(evaluations);
        Assert.True(evaluations[0].Triggered);
        Assert.Equal(50, evaluations[0].Score);
    }

    [Fact]
    public async Task Evaluate_AmountBelowThreshold_DoesNotTrigger()
    {
        FraudRule rule = CreateAmountRule(10000m, 50, FraudRuleAction.AlertOnly, true);
        (FraudRuleService service, List<FraudRuleEvaluation> evaluations) = CreateService(rule);
        Guid accountId = Guid.NewGuid();
        (int score, bool shouldBlock) = await service.EvaluateAsync(accountId, 5000m, TransactionType.Withdrawal);
        Assert.Equal(0, score);
        Assert.False(shouldBlock);
        Assert.Single(evaluations);
        Assert.False(evaluations[0].Triggered);
        Assert.Equal(0, evaluations[0].Score);
    }

    [Fact]
    public async Task Evaluate_InactiveRule_NeverTriggers()
    {
        FraudRule rule = CreateAmountRule(10000m, 50, FraudRuleAction.Block, false);
        (FraudRuleService service, List<FraudRuleEvaluation> evaluations) = CreateService(rule);
        Guid accountId = Guid.NewGuid();
        (int score, bool shouldBlock) = await service.EvaluateAsync(accountId, 15000m, TransactionType.Withdrawal);
        Assert.Equal(0, score);
        Assert.False(shouldBlock);
        Assert.Empty(evaluations);
    }

    [Fact]
    public async Task Evaluate_BlockRuleWithHighScore_BlocksTransaction()
    {
        FraudRule rule = CreateAmountRule(10000m, 90, FraudRuleAction.Block, true);
        (FraudRuleService service, List<FraudRuleEvaluation> evaluations) = CreateService(rule);
        Guid accountId = Guid.NewGuid();
        (int score, bool shouldBlock) = await service.EvaluateAsync(accountId, 15000m, TransactionType.Withdrawal);
        Assert.Equal(90, score);
        Assert.True(shouldBlock);
        Assert.Single(evaluations);
        Assert.True(evaluations[0].Triggered);
    }
}
