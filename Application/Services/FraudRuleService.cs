using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class FraudRuleService : IFraudRuleService
{
    private readonly IRepository<FraudRule> _rules;
    private readonly IRepository<FraudRuleEvaluation> _evaluations;
    private readonly IRepository<Transaction> _transactions;

    public FraudRuleService(IRepository<FraudRule> rules, IRepository<FraudRuleEvaluation> evaluations, IRepository<Transaction> transactions)
    {
        _rules = rules;
        _evaluations = evaluations;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<FraudRule>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FraudRule> rules = await _rules.GetAllAsync(cancellationToken);
        return rules.OrderBy(r => r.RuleCode).ToList();
    }

    public async Task<Result<FraudRule>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FraudRule? rule = await _rules.GetByIdAsync(id, cancellationToken);
        if (rule is null)
        {
            return Result<FraudRule>.Failure("Fraud rule not found.");
        }

        return Result<FraudRule>.Success(rule);
    }

    public async Task<Result<FraudRule>> CreateAsync(FraudRule rule, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rule.RuleCode))
        {
            return Result<FraudRule>.Failure("Rule code is required.");
        }

        if (rule.ThresholdValue < 0)
        {
            return Result<FraudRule>.Failure("Threshold value must not be negative.");
        }

        if (rule.RiskScore < 0 || rule.RiskScore > 100)
        {
            return Result<FraudRule>.Failure("Risk score must be between 0 and 100.");
        }

        await _rules.AddAsync(rule, cancellationToken);
        return Result<FraudRule>.Success(rule);
    }

    public async Task<Result<FraudRule>> UpdateAsync(FraudRule rule, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rule.RuleCode))
        {
            return Result<FraudRule>.Failure("Rule code is required.");
        }

        if (rule.ThresholdValue < 0)
        {
            return Result<FraudRule>.Failure("Threshold value must not be negative.");
        }

        if (rule.RiskScore < 0 || rule.RiskScore > 100)
        {
            return Result<FraudRule>.Failure("Risk score must be between 0 and 100.");
        }

        rule.UpdatedAt = DateTime.UtcNow;
        await _rules.UpdateAsync(rule, cancellationToken);
        return Result<FraudRule>.Success(rule);
    }

    public async Task<(int Score, bool ShouldBlock)> EvaluateAsync(Guid accountId, decimal amount, TransactionType transactionType, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FraudRule> rules = await _rules.FindAsync(r => r.IsActive, cancellationToken);
        IReadOnlyList<Transaction> recentTransactions = await _transactions.FindAsync(t => t.AccountId == accountId && t.TransactionDate >= DateTime.UtcNow.AddHours(-1), cancellationToken);
        int recentCount = recentTransactions.Count;
        int currentHour = DateTime.UtcNow.Hour;
        bool unusualHour = currentHour < 6 || currentHour >= 23;
        int totalScore = 0;
        int blockingScore = 0;
        bool blockingRuleTriggered = false;
        foreach (FraudRule rule in rules)
        {
            bool triggered = rule.RuleType switch
            {
                FraudRuleType.AmountThreshold => amount > rule.ThresholdValue,
                FraudRuleType.Velocity => recentCount > 5,
                FraudRuleType.NewDevice => true,
                FraudRuleType.UnusualHour => unusualHour,
                _ => false
            };
            FraudRuleEvaluation evaluation = new()
            {
                FraudRuleId = rule.Id,
                AccountId = accountId,
                TransactionId = null,
                Score = triggered ? rule.RiskScore : 0,
                Triggered = triggered,
                EvaluatedAt = DateTime.UtcNow
            };
            await _evaluations.AddAsync(evaluation, cancellationToken);
            if (!triggered)
            {
                continue;
            }

            totalScore += rule.RiskScore;
            if (rule.RuleType is FraudRuleType.AmountThreshold or FraudRuleType.Velocity)
            {
                blockingScore += rule.RiskScore;
                if (rule.Action == FraudRuleAction.Block)
                {
                    blockingRuleTriggered = true;
                }
            }
        }

        bool shouldBlock = blockingRuleTriggered || blockingScore >= 80;
        return (totalScore, shouldBlock);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        FraudRule? rule = await _rules.GetByIdAsync(id, cancellationToken);
        if (rule is null)
        {
            return Result.Failure("Fraud rule not found.");
        }

        await _rules.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _rules.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
