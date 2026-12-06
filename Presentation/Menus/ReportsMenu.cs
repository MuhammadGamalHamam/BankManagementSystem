using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class ReportsMenu : SectionMenuBase
{
    private readonly IAccountService _accountService;
    private readonly IReportingService _reportingService;

    public ReportsMenu(IAuditService auditService,
        IAccountService accountService,
        IReportingService reportingService) : base(auditService)
    {
        _accountService = accountService;
        _reportingService = reportingService;
    }

    internal Menu BuildReportsMenu()
    {
        return new Menu("Reports & Analytics", "Main > Reports & Analytics", new List<MenuItem>
        {
            new("Transactions by type", TransactionsByTypeReportAsync),
            new("Balance by branch", BalanceByBranchReportAsync),
            new("Loans by status", LoansByStatusReportAsync),
            new("Loans by type", LoansByTypeReportAsync),
            new("Cards by status", CardsByStatusReportAsync),
            new("Fees by month", FeesByMonthReportAsync),
            new("Interest by month", InterestByMonthReportAsync),
            new("Complaints by status", ComplaintsByStatusReportAsync),
            new("ATM usage", ATMUsageReportAsync),
            new("Vault by branch", VaultByBranchReportAsync),
            new("Customers by KYC status", CustomersByKYCReportAsync),
            new("Today's transactions", TodayTransactionsReportAsync),
            new("Guarantees by status", GuaranteesByStatusReportAsync),
            new("Disputes by reason", DisputesByReasonReportAsync),
            new("FX volume by currency", FxVolumeByCurrencyReportAsync),
            new("Customer segments distribution", SegmentsDistributionReportAsync),
            new("Safe box occupancy", SafeBoxOccupancyReportAsync),
            new("Restructures by status", RestructuresByStatusReportAsync),
            new("KYC completion rate", KycCompletionRateReportAsync),
            new("International transfers by country", InternationalTransfersByCountryReportAsync),
            new("Account statements by account", StatementsByAccountReportAsync),
            new("Fraud alerts by risk level", FraudAlertsByRiskLevelReportAsync),
            new("Loan applications by status", LoanApplicationsByStatusReportAsync),
            new("Direct debits due list", DirectDebitsDueReportAsync),
            new("Tax deductions by year", TaxDeductionsByYearReportAsync),
            new("Branch targets vs actual", BranchTargetsVsActualReportAsync),
            new("Wire transfers by status", WireTransfersByStatusReportAsync),
            new("Mobile sessions by customer", MobileSessionsByCustomerReportAsync),
new("Mortgages by status", MortgagesByStatusReportAsync),
new("Credit cards by status", CreditCardsByStatusReportAsync),
new("Fund holdings by fund", FundHoldingsByFundReportAsync),

new("Instant payments by status", InstantPaymentsByStatusReportAsync),
new("E-wallet transactions by type", EWalletTransactionsByTypeReportAsync),
new("Cardless withdrawals by status", CardlessWithdrawalsByStatusReportAsync),

new("Fraud evaluations by rule", FraudEvaluationsByRuleReportAsync),
new("AML alerts by risk level", AmlAlertsByRiskLevelReportAsync),
new("AML alerts by status", AmlAlertsByStatusReportAsync),

new("Financial statements by type", FinancialStatementsByTypeReportAsync),
new("Customer analytics by churn risk", CustomerAnalyticsByChurnRiskReportAsync),
new("Liquidity forecasts by branch", LiquidityForecastsByBranchReportAsync),
new("Regulatory reports by status", RegulatoryReportsByStatusReportAsync),
new("Support tickets by status", SupportTicketsByStatusReportAsync),
new("Smart alerts by type", SmartAlertsByTypeReportAsync),

new("Approval requests by status", ApprovalRequestsByStatusReportAsync),
new("Employee performance by score", EmployeePerformanceByScoreReportAsync),

        });
    }

    private async Task<bool> TransactionsByTypeReportAsync()
    {
        ConsoleHelper.PrintHeader("Transactions by Type");
        IReadOnlyList<(TransactionType Type, int Count, decimal Total)> rows = await _reportingService.TransactionsByTypeAsync();
        foreach ((TransactionType type, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {type,-12} : {count,5} transactions, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> BalanceByBranchReportAsync()
    {
        ConsoleHelper.PrintHeader("Balance by Branch");
        IReadOnlyList<(string BranchName, decimal TotalBalance, int AccountCount)> rows = await _reportingService.BalanceByBranchAsync();
        foreach ((string branchName, decimal totalBalance, int accountCount) in rows)
        {
            System.Console.WriteLine($" {branchName,-30} : {totalBalance,12:0.00}  ({accountCount} accounts)");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> LoansByStatusReportAsync()
    {
        ConsoleHelper.PrintHeader("Loans by Status");
        IReadOnlyList<(LoanStatus Status, int Count, decimal Total)> rows = await _reportingService.LoansByStatusAsync();
        foreach ((LoanStatus status, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {status,-12} : {count,5} loans, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> LoansByTypeReportAsync()
    {
        ConsoleHelper.PrintHeader("Loans by Type");
        IReadOnlyList<(LoanType Type, int Count, decimal Total)> rows = await _reportingService.LoansByTypeAsync();
        foreach ((LoanType type, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {type,-12} : {count,5} loans, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> CardsByStatusReportAsync()
    {
        ConsoleHelper.PrintHeader("Cards by Status");
        IReadOnlyList<(CardStatus Status, int Count)> rows = await _reportingService.CardsByStatusAsync();
        foreach ((CardStatus status, int count) in rows)
        {
            System.Console.WriteLine($" {status,-12} : {count,5} cards");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> FeesByMonthReportAsync()
    {
        ConsoleHelper.PrintHeader("Fees by Month");
        IReadOnlyList<(string Month, decimal Total, int Count)> rows = await _reportingService.FeesByMonthAsync();
        foreach ((string month, decimal total, int count) in rows)
        {
            System.Console.WriteLine($" {month,-10} : {total,12:0.00}  ({count} fees)");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> InterestByMonthReportAsync()
    {
        ConsoleHelper.PrintHeader("Interest by Month");
        IReadOnlyList<(string Month, decimal Total, int Count)> rows = await _reportingService.InterestByMonthAsync();
        foreach ((string month, decimal total, int count) in rows)
        {
            System.Console.WriteLine($" {month,-10} : {total,12:0.00}  ({count} accruals)");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ComplaintsByStatusReportAsync()
    {
        ConsoleHelper.PrintHeader("Complaints by Status");
        IReadOnlyList<(ComplaintStatus Status, int Count)> rows = await _reportingService.ComplaintsByStatusAsync();
        foreach ((ComplaintStatus status, int count) in rows)
        {
            System.Console.WriteLine($" {status,-14} : {count,5} complaints");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ATMUsageReportAsync()
    {
        ConsoleHelper.PrintHeader("ATM Usage");
        IReadOnlyList<(string Location, int Count, decimal Total)> rows = await _reportingService.ATMUsageAsync();
        foreach ((string location, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {location,-30} : {count,5} transactions, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> VaultByBranchReportAsync()
    {
        ConsoleHelper.PrintHeader("Vault by Branch");
        IReadOnlyList<(string BranchName, decimal CashIn, decimal CashOut, decimal Position)> rows = await _reportingService.VaultByBranchAsync();
        foreach ((string branchName, decimal cashIn, decimal cashOut, decimal position) in rows)
        {
            System.Console.WriteLine($" {branchName,-30} : in {cashIn,10:0.00} out {cashOut,10:0.00} position {position,10:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> CustomersByKYCReportAsync()
    {
        ConsoleHelper.PrintHeader("Customers by KYC Status");
        IReadOnlyList<(KYCStatus Status, int Count)> rows = await _reportingService.CustomersByKYCAsync();
        foreach ((KYCStatus status, int count) in rows)
        {
            System.Console.WriteLine($" {status,-12} : {count,5} customers");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> TodayTransactionsReportAsync()
    {
        ConsoleHelper.PrintHeader("Today's Transactions");
        IReadOnlyList<Transaction> transactions = await _reportingService.ListTodayTransactionsAsync();
        MenuHelper.BrowsePaged(transactions, t => $"{t.TransactionDate:HH:mm} - {t.TransactionType} - {t.Amount.Amount:0.00} - {t.Reference}", "Today's transactions");
        return true;
    }

    private async Task<bool> GuaranteesByStatusReportAsync()
    {
        ConsoleHelper.PrintHeader("Guarantees by Status");
        IReadOnlyList<(GuaranteeStatus Status, int Count, decimal Total)> rows = await _reportingService.GuaranteesByStatusAsync();
        foreach ((GuaranteeStatus status, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {status,-12} : {count,5} guarantees, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> DisputesByReasonReportAsync()
    {
        ConsoleHelper.PrintHeader("Disputes by Reason");
        IReadOnlyList<(DisputeReason Reason, int Count, decimal Total)> rows = await _reportingService.DisputesByReasonAsync();
        foreach ((DisputeReason reason, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {reason,-14} : {count,5} disputes, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    internal async Task<bool> FxVolumeByCurrencyReportAsync()
    {
        ConsoleHelper.PrintHeader("FX Volume by Currency");
        IReadOnlyList<(string Currency, int Count, decimal Total)> rows = await _reportingService.FxVolumeByCurrencyAsync();
        foreach ((string currency, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {currency,-8} : {count,5} transactions, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> SegmentsDistributionReportAsync()
    {
        ConsoleHelper.PrintHeader("Customer Segments Distribution");
        IReadOnlyList<(string SegmentName, int Count)> rows = await _reportingService.SegmentsDistributionAsync();
        foreach ((string segmentName, int count) in rows)
        {
            System.Console.WriteLine($" {segmentName,-30} : {count,5} customers");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> SafeBoxOccupancyReportAsync()
    {
        ConsoleHelper.PrintHeader("Safe Box Occupancy");
        IReadOnlyList<(string BranchName, int Rented, int Total)> rows = await _reportingService.SafeBoxOccupancyAsync();
        foreach ((string branchName, int rented, int total) in rows)
        {
            System.Console.WriteLine($" {branchName,-30} : {rented,5} rented / {total,5} total");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> RestructuresByStatusReportAsync()
    {
        ConsoleHelper.PrintHeader("Restructures by Status");
        IReadOnlyList<(RestructureStatus Status, int Count)> rows = await _reportingService.RestructuresByStatusAsync();
        foreach ((RestructureStatus status, int count) in rows)
        {
            System.Console.WriteLine($" {status,-12} : {count,5} restructures");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> KycCompletionRateReportAsync()
    {
        ConsoleHelper.PrintHeader("KYC Completion Rate");
        (int totalCustomers, int reviewedCustomers, double completionRate) = await _reportingService.KycCompletionRateAsync();
        System.Console.WriteLine($"Total customers: {totalCustomers}");
        System.Console.WriteLine($"Reviewed customers: {reviewedCustomers}");
        System.Console.WriteLine($"Completion rate: {completionRate:0.00}%");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> InternationalTransfersByCountryReportAsync()
    {
        ConsoleHelper.PrintHeader("International Transfers by Country");
        IReadOnlyList<(string Country, int Count, decimal Total)> rows = await _reportingService.InternationalTransfersByCountryAsync();
        foreach ((string country, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {country,-20} : {count,5} transfers, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> StatementsByAccountReportAsync()
    {
        ConsoleHelper.PrintHeader("Account Statements by Account");
        IReadOnlyList<(Guid AccountId, int Count, decimal TotalCredits, decimal TotalDebits)> rows = await _reportingService.StatementsByAccountAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        foreach ((Guid accountId, int count, decimal totalCredits, decimal totalDebits) in rows)
        {
            string accountNumber = accounts.FirstOrDefault(a => a.Id == accountId)?.AccountNumber.Value ?? accountId.ToString();
            System.Console.WriteLine($" {accountNumber,-14} : {count,5} statements, credits {totalCredits:0.00}, debits {totalDebits:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> FraudAlertsByRiskLevelReportAsync()
    {
        ConsoleHelper.PrintHeader("Fraud Alerts by Risk Level");
        IReadOnlyList<(string RiskLevel, int Count)> rows = await _reportingService.FraudAlertsByRiskLevelAsync();
        foreach ((string riskLevel, int count) in rows)
        {
            System.Console.WriteLine($" {riskLevel,-12} : {count,5} alerts");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> LoanApplicationsByStatusReportAsync()
    {
        ConsoleHelper.PrintHeader("Loan Applications by Status");
        IReadOnlyList<(LoanApplicationStatus Status, int Count, decimal Total)> rows = await _reportingService.LoanApplicationsByStatusAsync();
        foreach ((LoanApplicationStatus status, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {status,-12} : {count,5} applications, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> DirectDebitsDueReportAsync()
    {
        ConsoleHelper.PrintHeader("Direct Debits Due");
        IReadOnlyList<DirectDebit> rows = await _reportingService.DirectDebitsDueListAsync();
        foreach (DirectDebit debit in rows)
        {
            System.Console.WriteLine($" {debit.PayeeName,-25} : {debit.Amount.Amount,10:0.00}  due {debit.NextDebitDate:yyyy-MM-dd}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> TaxDeductionsByYearReportAsync()
    {
        ConsoleHelper.PrintHeader("Tax Deductions by Year");
        IReadOnlyList<(int TaxYear, int Count, decimal Total)> rows = await _reportingService.TaxDeductionsByYearAsync();
        foreach ((int taxYear, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {taxYear,-6} : {count,5} deductions, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> BranchTargetsVsActualReportAsync()
    {
        ConsoleHelper.PrintHeader("Branch Targets vs Actual");
        IReadOnlyList<(string BranchName, DateTime TargetMonth, decimal TargetDeposits, decimal ActualDeposits, double DepositAchievement, decimal TargetLoans, decimal ActualLoans, double LoanAchievement)> rows = await _reportingService.BranchTargetsVsActualAsync();
        foreach ((string branchName, DateTime targetMonth, decimal targetDeposits, decimal actualDeposits, double depositAchievement, decimal targetLoans, decimal actualLoans, double loanAchievement) in rows)
        {
            System.Console.WriteLine($" {branchName,-20} {targetMonth:yyyy-MM} : deposits {actualDeposits:0.00}/{targetDeposits:0.00} ({depositAchievement:0.0}%), loans {actualLoans:0.00}/{targetLoans:0.00} ({loanAchievement:0.0}%)");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> WireTransfersByStatusReportAsync()
    {
        ConsoleHelper.PrintHeader("Wire Transfers by Status");
        IReadOnlyList<(WireTransferStatus Status, int Count, decimal Total)> rows = await _reportingService.WireTransfersByStatusAsync();
        foreach ((WireTransferStatus status, int count, decimal total) in rows)
        {
            System.Console.WriteLine($" {status,-12} : {count,5} transfers, total {total:0.00}");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> MobileSessionsByCustomerReportAsync()
    {
        ConsoleHelper.PrintHeader("Mobile Sessions by Customer");
        IReadOnlyList<(Guid CustomerId, string CustomerName, int Count)> rows = await _reportingService.MobileSessionsByCustomerAsync();
        foreach ((Guid customerId, string customerName, int count) in rows)
        {
            System.Console.WriteLine($" {customerName,-25} : {count,5} sessions");
        }

        MenuHelper.Pause();
        return true;
    }
private async Task<bool> MortgagesByStatusReportAsync()
{
    ConsoleHelper.PrintHeader("Mortgages by Status");
    IReadOnlyList<(MortgageStatus Status, int Count, decimal Total)> rows = await _reportingService.MortgagesByStatusAsync();
    foreach ((MortgageStatus status, int count, decimal total) in rows)
    {
        System.Console.WriteLine($" {status,-12} : {count,5} mortgages, total {total:0.00}");
    }

    MenuHelper.Pause();
    return true;
}

private async Task<bool> CreditCardsByStatusReportAsync()
{
    ConsoleHelper.PrintHeader("Credit Cards by Status");
    IReadOnlyList<(CreditCardStatus Status, int Count)> rows = await _reportingService.CreditCardsByStatusAsync();
    foreach ((CreditCardStatus status, int count) in rows)
    {
        System.Console.WriteLine($" {status,-12} : {count,5} cards");
    }

    MenuHelper.Pause();
    return true;
}

private async Task<bool> FundHoldingsByFundReportAsync()
{
    ConsoleHelper.PrintHeader("Fund Holdings by Fund");
    IReadOnlyList<(string FundCode, int Count, decimal TotalValue)> rows = await _reportingService.FundHoldingsByFundAsync();
    foreach ((string fundCode, int count, decimal totalValue) in rows)
    {
        System.Console.WriteLine($" {fundCode,-10} : {count,5} holdings, total value {totalValue:0.00}");
    }

    MenuHelper.Pause();
    return true;
}
private async Task<bool> InstantPaymentsByStatusReportAsync()
{
    ConsoleHelper.PrintHeader("Instant Payments by Status");
    IReadOnlyList<(InstantPaymentStatus Status, int Count, decimal Total)> rows = await _reportingService.InstantPaymentsByStatusAsync();
    foreach ((InstantPaymentStatus status, int count, decimal total) in rows)
    {
        System.Console.WriteLine($" {status,-12} : {count,5} payments, total {total:0.00}");
    }

    MenuHelper.Pause();
    return true;
}

private async Task<bool> EWalletTransactionsByTypeReportAsync()
{
    ConsoleHelper.PrintHeader("E-Wallet Transactions by Type");
    IReadOnlyList<(EWalletTransactionType Type, int Count, decimal Total)> rows = await _reportingService.EWalletTransactionsByTypeAsync();
    foreach ((EWalletTransactionType type, int count, decimal total) in rows)
    {
        System.Console.WriteLine($" {type,-12} : {count,5} transactions, total {total:0.00}");
    }

    MenuHelper.Pause();
    return true;
}

private async Task<bool> CardlessWithdrawalsByStatusReportAsync()
{
    ConsoleHelper.PrintHeader("Cardless Withdrawals by Status");
    IReadOnlyList<(CardlessWithdrawalStatus Status, int Count, decimal Total)> rows = await _reportingService.CardlessWithdrawalsByStatusAsync();
    foreach ((CardlessWithdrawalStatus status, int count, decimal total) in rows)
    {
        System.Console.WriteLine($" {status,-12} : {count,5} withdrawals, total {total:0.00}");
    }

    MenuHelper.Pause();
    return true;
}
private async Task<bool> FraudEvaluationsByRuleReportAsync()
{
    ConsoleHelper.PrintHeader("Fraud Evaluations by Rule");
    IReadOnlyList<(string RuleName, int TriggeredCount, int TotalCount)> rows = await _reportingService.FraudEvaluationsByRuleAsync();
    foreach ((string ruleName, int triggeredCount, int totalCount) in rows)
    {
        System.Console.WriteLine($" {ruleName,-25} : {triggeredCount,5} triggered of {totalCount,5} evaluations");
    }

    MenuHelper.Pause();
    return true;
}

private async Task<bool> AmlAlertsByRiskLevelReportAsync()
{
    ConsoleHelper.PrintHeader("AML Alerts by Risk Level");
    IReadOnlyList<(RiskLevel RiskLevel, int Count, decimal TotalAmount)> rows = await _reportingService.AmlAlertsByRiskLevelAsync();
    foreach ((RiskLevel riskLevel, int count, decimal totalAmount) in rows)
    {
        System.Console.WriteLine($" {riskLevel,-12} : {count,5} alerts, total {totalAmount:0.00}");
    }

    MenuHelper.Pause();
    return true;
}

private async Task<bool> AmlAlertsByStatusReportAsync()
{
    ConsoleHelper.PrintHeader("AML Alerts by Status");
    IReadOnlyList<(AmlAlertStatus Status, int Count, decimal TotalAmount)> rows = await _reportingService.AmlAlertsByStatusAsync();
    foreach ((AmlAlertStatus status, int count, decimal totalAmount) in rows)
    {
        System.Console.WriteLine($" {status,-12} : {count,5} alerts, total {totalAmount:0.00}");
    }

    MenuHelper.Pause();
    return true;
}
private async Task<bool> FinancialStatementsByTypeReportAsync()
{
    IReadOnlyList<(FinancialStatementType Type, int Count, decimal TotalIncome, decimal TotalExpenses, decimal NetResult)> rows = await _reportingService.FinancialStatementsByTypeAsync();
    Console.WriteLine("Financial statements by type:");
    foreach (var row in rows)
    {
        Console.WriteLine($"- {row.Type}: {row.Count} statements, income {row.TotalIncome:C}, expenses {row.TotalExpenses:C}, net {row.NetResult:C}");
    }
    return true;
}

private async Task<bool> CustomerAnalyticsByChurnRiskReportAsync()
{
    IReadOnlyList<(int ChurnRisk, int Count, double AvgActivityScore, decimal TotalVolume)> rows = await _reportingService.CustomerAnalyticsByChurnRiskAsync();
    Console.WriteLine("Customer analytics by churn risk:");
    foreach (var row in rows)
    {
        Console.WriteLine($"- Churn risk {row.ChurnRisk}: {row.Count} customers, avg activity {row.AvgActivityScore:F1}, volume {row.TotalVolume:C}");
    }
    return true;
}

private async Task<bool> LiquidityForecastsByBranchReportAsync()
{
    IReadOnlyList<(string BranchName, decimal ExpectedInflows, decimal ExpectedOutflows, decimal NetCash)> rows = await _reportingService.LiquidityForecastsByBranchAsync();
    Console.WriteLine("Liquidity forecasts by branch:");
    foreach (var row in rows)
    {
        Console.WriteLine($"- {row.BranchName}: inflows {row.ExpectedInflows:C}, outflows {row.ExpectedOutflows:C}, net cash {row.NetCash:C}");
    }
    return true;
}

private async Task<bool> RegulatoryReportsByStatusReportAsync()
{
    IReadOnlyList<(RegulatoryReportStatus Status, int Count, decimal TotalAmount)> rows = await _reportingService.RegulatoryReportsByStatusAsync();
    Console.WriteLine("Regulatory reports by status:");
    foreach (var row in rows)
    {
        Console.WriteLine($"- {row.Status}: {row.Count} reports, total amount {row.TotalAmount:C}");
    }
    return true;
}

private async Task<bool> SupportTicketsByStatusReportAsync()
{
    IReadOnlyList<(SupportTicketStatus Status, int Count)> rows = await _reportingService.SupportTicketsByStatusAsync();
    Console.WriteLine("Support tickets by status:");
    foreach (var row in rows)
    {
        Console.WriteLine($"- {row.Status}: {row.Count} tickets");
    }
    return true;
}

private async Task<bool> SmartAlertsByTypeReportAsync()
{
    IReadOnlyList<(SmartAlertType Type, int Count, int UnreadCount)> rows = await _reportingService.SmartAlertsByTypeAsync();
    Console.WriteLine("Smart alerts by type:");
    foreach (var row in rows)
    {
        Console.WriteLine($"- {row.Type}: {row.Count} alerts, {row.UnreadCount} unread");
    }
    return true;
}
private async Task<bool> ApprovalRequestsByStatusReportAsync()
{
    ConsoleHelper.PrintHeader("Approval Requests by Status");
    IReadOnlyList<(ApprovalRequestStatus Status, int Count, decimal TotalAmount)> rows = await _reportingService.ApprovalRequestsByStatusAsync();
    foreach ((ApprovalRequestStatus status, int count, decimal total) in rows)
    {
        System.Console.WriteLine($" {status,-10} : {count,5} requests, total {total:0.00}");
    }

    MenuHelper.Pause();
    return true;
}

private async Task<bool> EmployeePerformanceByScoreReportAsync()
{
    ConsoleHelper.PrintHeader("Employee Performance by Score");
    IReadOnlyList<(string ScoreBand, int Count, double AverageScore)> rows = await _reportingService.EmployeePerformanceByScoreAsync();
    foreach ((string band, int count, double average) in rows)
    {
        System.Console.WriteLine($" {band,-10} : {count,5} reviews, average score {average:0.00}");
    }

    MenuHelper.Pause();
    return true;
}
}
