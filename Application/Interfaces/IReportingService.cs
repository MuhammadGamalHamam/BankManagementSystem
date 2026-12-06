using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IReportingService
{
    Task<IReadOnlyList<(TransactionType Type, int Count, decimal Total)>> TransactionsByTypeAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string BranchName, decimal TotalBalance, int AccountCount)>> BalanceByBranchAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(LoanStatus Status, int Count, decimal Total)>> LoansByStatusAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(LoanType Type, int Count, decimal Total)>> LoansByTypeAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(CardStatus Status, int Count)>> CardsByStatusAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string Month, decimal Total, int Count)>> FeesByMonthAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string Month, decimal Total, int Count)>> InterestByMonthAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(ComplaintStatus Status, int Count)>> ComplaintsByStatusAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string Location, int Count, decimal Total)>> ATMUsageAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string BranchName, decimal CashIn, decimal CashOut, decimal Position)>> VaultByBranchAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(KYCStatus Status, int Count)>> CustomersByKYCAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> ListTodayTransactionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(GuaranteeStatus Status, int Count, decimal Total)>> GuaranteesByStatusAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(DisputeReason Reason, int Count, decimal Total)>> DisputesByReasonAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string Currency, int Count, decimal Total)>> FxVolumeByCurrencyAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string SegmentName, int Count)>> SegmentsDistributionAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string BranchName, int Rented, int Total)>> SafeBoxOccupancyAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(RestructureStatus Status, int Count)>> RestructuresByStatusAsync(CancellationToken cancellationToken = default);
    Task<(int TotalCustomers, int ReviewedCustomers, double CompletionRate)> KycCompletionRateAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string Country, int Count, decimal Total)>> InternationalTransfersByCountryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(Guid AccountId, int Count, decimal TotalCredits, decimal TotalDebits)>> StatementsByAccountAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string RiskLevel, int Count)>> FraudAlertsByRiskLevelAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(LoanApplicationStatus Status, int Count, decimal Total)>> LoanApplicationsByStatusAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DirectDebit>> DirectDebitsDueListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(int TaxYear, int Count, decimal Total)>> TaxDeductionsByYearAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string BranchName, DateTime TargetMonth, decimal TargetDeposits, decimal ActualDeposits, double DepositAchievement, decimal TargetLoans, decimal ActualLoans, double LoanAchievement)>> BranchTargetsVsActualAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(WireTransferStatus Status, int Count, decimal Total)>> WireTransfersByStatusAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(Guid CustomerId, string CustomerName, int Count)>> MobileSessionsByCustomerAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(MortgageStatus Status, int Count, decimal Total)>> MortgagesByStatusAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(CreditCardStatus Status, int Count)>> CreditCardsByStatusAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(string FundCode, int Count, decimal TotalValue)>> FundHoldingsByFundAsync(CancellationToken cancellationToken = default);

Task<IReadOnlyList<(InstantPaymentStatus Status, int Count, decimal Total)>> InstantPaymentsByStatusAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(EWalletTransactionType Type, int Count, decimal Total)>> EWalletTransactionsByTypeAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(CardlessWithdrawalStatus Status, int Count, decimal Total)>> CardlessWithdrawalsByStatusAsync(CancellationToken cancellationToken = default);

Task<IReadOnlyList<(string RuleName, int TriggeredCount, int TotalCount)>> FraudEvaluationsByRuleAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(RiskLevel RiskLevel, int Count, decimal TotalAmount)>> AmlAlertsByRiskLevelAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(AmlAlertStatus Status, int Count, decimal TotalAmount)>> AmlAlertsByStatusAsync(CancellationToken cancellationToken = default);

Task<IReadOnlyList<(FinancialStatementType Type, int Count, decimal TotalIncome, decimal TotalExpenses, decimal NetResult)>> FinancialStatementsByTypeAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(int ChurnRisk, int Count, double AvgActivityScore, decimal TotalVolume)>> CustomerAnalyticsByChurnRiskAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(string BranchName, decimal ExpectedInflows, decimal ExpectedOutflows, decimal NetCash)>> LiquidityForecastsByBranchAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(RegulatoryReportStatus Status, int Count, decimal TotalAmount)>> RegulatoryReportsByStatusAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(SupportTicketStatus Status, int Count)>> SupportTicketsByStatusAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(SmartAlertType Type, int Count, int UnreadCount)>> SmartAlertsByTypeAsync(CancellationToken cancellationToken = default);

Task<IReadOnlyList<(ApprovalRequestStatus Status, int Count, decimal TotalAmount)>> ApprovalRequestsByStatusAsync(CancellationToken cancellationToken = default);
Task<IReadOnlyList<(string ScoreBand, int Count, double AverageScore)>> EmployeePerformanceByScoreAsync(CancellationToken cancellationToken = default);

}
