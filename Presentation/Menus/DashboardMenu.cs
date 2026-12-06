using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class DashboardMenu : SectionMenuBase
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;
    private readonly IDashboardService _dashboardService;

    public DashboardMenu(IAuditService auditService,
        ICustomerService customerService,
        IAccountService accountService,
        ITransactionService transactionService,
        IDashboardService dashboardService) : base(auditService)
    {
        _customerService = customerService;
        _accountService = accountService;
        _transactionService = transactionService;
        _dashboardService = dashboardService;
    }

    internal Menu BuildDashboardMenu()
    {
        return new Menu("Dashboard", "Main > Dashboard", new List<MenuItem>
        {
            new("Show dashboard KPIs", ShowDashboardAsync),
            new("Global search (customers & accounts)", GlobalSearchAsync),
            new("Today's transactions", TodayTransactionsAsync)
        });
    }

    private async Task<bool> ShowDashboardAsync()
    {
        ConsoleHelper.PrintHeader("Dashboard");
        decimal totalBalance = await _dashboardService.TotalBalanceAsync();
        System.Console.WriteLine($"Total balance: {totalBalance:0.00}");
        decimal depositsToday = await _dashboardService.TotalDepositsTodayAsync();
        System.Console.WriteLine($"Total deposits today: {depositsToday:0.00}");
        decimal withdrawalsToday = await _dashboardService.TotalWithdrawalsTodayAsync();
        System.Console.WriteLine($"Total withdrawals today: {withdrawalsToday:0.00}");
        int activeLoans = await _dashboardService.ActiveLoansCountAsync();
        System.Console.WriteLine($"Active loans: {activeLoans}");
        int overdueInstallments = await _dashboardService.OverdueInstallmentsCountAsync();
        System.Console.WriteLine($"Overdue installments: {overdueInstallments}");
        int pendingLoans = await _dashboardService.PendingLoansCountAsync();
        System.Console.WriteLine($"Pending loans: {pendingLoans}");
        int activeCards = await _dashboardService.ActiveCardsCountAsync();
        System.Console.WriteLine($"Active cards: {activeCards}");
        int pendingComplaints = await _dashboardService.PendingComplaintsCountAsync();
        System.Console.WriteLine($"Pending complaints: {pendingComplaints}");
        int pendingRequests = await _dashboardService.PendingServiceRequestsCountAsync();
        System.Console.WriteLine($"Pending service requests: {pendingRequests}");
        int unreadMessages = await _dashboardService.UnreadMessagesCountAsync(CurrentUser.Id);
        System.Console.WriteLine($"Unread messages: {unreadMessages}");
        int pendingLeaves = await _dashboardService.PendingLeavesCountAsync();
        System.Console.WriteLine($"Pending leaves: {pendingLeaves}");
        int unpaidPayroll = await _dashboardService.PayrollUnpaidThisMonthCountAsync();
        System.Console.WriteLine($"Unpaid payroll this month: {unpaidPayroll}");
        int lowCashAtms = await _dashboardService.LowCashATMsCountAsync();
        System.Console.WriteLine($"Low cash ATMs: {lowCashAtms}");
        decimal feesThisMonth = await _dashboardService.TotalFeesThisMonthAsync();
        System.Console.WriteLine($"Total fees this month: {feesThisMonth:0.00}");
        int pendingKycReviews = await _dashboardService.PendingKycReviewsCountAsync();
        System.Console.WriteLine($"Pending KYC reviews: {pendingKycReviews}");
        int openDisputes = await _dashboardService.OpenDisputesCountAsync();
        System.Console.WriteLine($"Open disputes: {openDisputes}");
        int pendingRestructures = await _dashboardService.PendingRestructuresCountAsync();
        System.Console.WriteLine($"Pending restructures: {pendingRestructures}");
        int pendingInternationalTransfers = await _dashboardService.PendingInternationalTransfersCountAsync();
        System.Console.WriteLine($"Pending international transfers: {pendingInternationalTransfers}");
        int rentedSafeBoxes = await _dashboardService.RentedSafeBoxesCountAsync();
        System.Console.WriteLine($"Rented safe boxes: {rentedSafeBoxes}");
        int activeGuarantees = await _dashboardService.ActiveGuaranteesCountAsync();
        System.Console.WriteLine($"Active guarantees: {activeGuarantees}");
        int expiringGuarantees = await _dashboardService.ExpiringGuaranteesCountAsync();
        System.Console.WriteLine($"Expiring guarantees: {expiringGuarantees}");
        int scheduledPaymentsDue = await _dashboardService.ScheduledPaymentsDueCountAsync();
        System.Console.WriteLine($"Scheduled payments due: {scheduledPaymentsDue}");
        int jointAccounts = await _dashboardService.JointAccountsCountAsync();
        System.Console.WriteLine($"Joint accounts: {jointAccounts}");
        double averageCreditScore = await _dashboardService.AverageCreditScoreAsync();
        System.Console.WriteLine($"Average credit score: {averageCreditScore:0.00}");
        int pendingLoanApplications = await _dashboardService.PendingLoanApplicationsCountAsync();
        System.Console.WriteLine($"Pending loan applications: {pendingLoanApplications}");
        int activeAccountFreezes = await _dashboardService.ActiveAccountFreezesCountAsync();
        System.Console.WriteLine($"Active account freezes: {activeAccountFreezes}");
        int openFraudAlerts = await _dashboardService.OpenFraudAlertsCountAsync();
        System.Console.WriteLine($"Open fraud alerts: {openFraudAlerts}");
        int directDebitsDue = await _dashboardService.DirectDebitsDueCountAsync();
        System.Console.WriteLine($"Direct debits due: {directDebitsDue}");
        int statementsThisMonth = await _dashboardService.StatementsGeneratedThisMonthCountAsync();
        System.Console.WriteLine($"Statements generated this month: {statementsThisMonth}");
        int activeOverdraftFacilities = await _dashboardService.ActiveOverdraftFacilitiesCountAsync();
        System.Console.WriteLine($"Active overdraft facilities: {activeOverdraftFacilities}");
        int pendingDocumentVerifications = await _dashboardService.PendingDocumentVerificationsCountAsync();
        System.Console.WriteLine($"Pending document verifications: {pendingDocumentVerifications}");
        int failedSmsThisMonth = await _dashboardService.FailedSmsThisMonthCountAsync();
        System.Console.WriteLine($"Failed SMS this month: {failedSmsThisMonth}");
        int mobileLoginsToday = await _dashboardService.MobileLoginsTodayCountAsync();
        System.Console.WriteLine($"Mobile logins today: {mobileLoginsToday}");
        int taxDeductedThisYear = await _dashboardService.TaxDeductedThisYearCountAsync();
        System.Console.WriteLine($"Tax deducted this year: {taxDeductedThisYear}");
int activeMortgages = await _dashboardService.ActiveMortgagesCountAsync();
System.Console.WriteLine($"Active mortgages: {activeMortgages}");
int activeCreditCards = await _dashboardService.ActiveCreditCardsCountAsync();
System.Console.WriteLine($"Active credit cards: {activeCreditCards}");
decimal totalFundValue = await _dashboardService.TotalFundValueAsync();
System.Console.WriteLine($"Total fund value: {totalFundValue:0.00}");
int activeInsurancePolicies = await _dashboardService.ActiveInsurancePoliciesCountAsync();
System.Console.WriteLine($"Active insurance policies: {activeInsurancePolicies}");
int pendingGuardianConsents = await _dashboardService.PendingGuardianConsentsCountAsync();
System.Console.WriteLine($"Pending guardian consents: {pendingGuardianConsents}");
int activeTermDepositRateTiers = await _dashboardService.ActiveTermDepositRateTiersCountAsync();
System.Console.WriteLine($"Active term deposit rate tiers: {activeTermDepositRateTiers}");
int pendingInstantPayments = await _dashboardService.PendingInstantPaymentsCountAsync();
System.Console.WriteLine($"Pending instant payments: {pendingInstantPayments}");
int activePaymentLinks = await _dashboardService.ActivePaymentLinksCountAsync();
System.Console.WriteLine($"Active payment links: {activePaymentLinks}");
decimal totalEWalletBalance = await _dashboardService.TotalEWalletBalanceAsync();
System.Console.WriteLine($"Total e-wallet balance: {totalEWalletBalance:0.00}");
int pendingCardlessWithdrawals = await _dashboardService.PendingCardlessWithdrawalsCountAsync();
System.Console.WriteLine($"Pending cardless withdrawals: {pendingCardlessWithdrawals}");
int pendingBulkPayrollBatches = await _dashboardService.PendingBulkPayrollBatchesCountAsync();
System.Console.WriteLine($"Pending bulk payroll batches: {pendingBulkPayrollBatches}");
int activeMerchantMandates = await _dashboardService.ActiveMerchantMandatesCountAsync();
System.Console.WriteLine($"Active merchant mandates: {activeMerchantMandates}");
int openAmlAlerts = await _dashboardService.OpenAmlAlertsCountAsync();
System.Console.WriteLine($"Open AML alerts: {openAmlAlerts}");
int activeFraudRules = await _dashboardService.ActiveFraudRulesCountAsync();
System.Console.WriteLine($"Active fraud rules: {activeFraudRules}");
int triggeredFraudEvaluations = await _dashboardService.TriggeredFraudEvaluationsCountAsync();
System.Console.WriteLine($"Triggered fraud evaluations: {triggeredFraudEvaluations}");
int trustedDevices = await _dashboardService.TrustedDevicesCountAsync();
System.Console.WriteLine($"Trusted devices: {trustedDevices}");
int highRiskCustomers = await _dashboardService.HighRiskCustomersCountAsync();
System.Console.WriteLine($"High risk customers: {highRiskCustomers}");
int pendingOtpCodes = await _dashboardService.PendingOtpCodesCountAsync();
System.Console.WriteLine($"Pending OTP codes: {pendingOtpCodes}");
int openSupportTickets = await _dashboardService.OpenSupportTicketsCountAsync();
System.Console.WriteLine($"Open support tickets: {openSupportTickets}");
int unreadSmartAlerts = await _dashboardService.UnreadSmartAlertsCountAsync();
System.Console.WriteLine($"Unread smart alerts: {unreadSmartAlerts}");
int highChurnRiskCustomers = await _dashboardService.HighChurnRiskCustomersCountAsync();
System.Console.WriteLine($"High churn risk customers: {highChurnRiskCustomers}");
int submittedRegulatoryReports = await _dashboardService.SubmittedRegulatoryReportsCountAsync();
System.Console.WriteLine($"Submitted regulatory reports: {submittedRegulatoryReports}");
int financialStatementsThisYear = await _dashboardService.FinancialStatementsThisYearCountAsync();
System.Console.WriteLine($"Financial statements this year: {financialStatementsThisYear}");
int pendingApprovalRequests = await _dashboardService.PendingApprovalRequestsCountAsync();
System.Console.WriteLine($"Pending approval requests: {pendingApprovalRequests}");
int activePermissions = await _dashboardService.ActivePermissionsCountAsync();
System.Console.WriteLine($"Active permissions: {activePermissions}");
int failedBackups = await _dashboardService.FailedBackupsCountAsync();
System.Console.WriteLine($"Failed backups: {failedBackups}");
int errorSystemLogs = await _dashboardService.ErrorSystemLogsCountAsync();
System.Console.WriteLine($"Error system logs: {errorSystemLogs}");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> GlobalSearchAsync()
    {
        ConsoleHelper.PrintHeader("Global Search");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<Customer> customers = await _customerService.SearchAsync(term);
        MenuHelper.BrowsePaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - KYC: {c.KYCStatus}", "Matching customers");
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Account> matchedAccounts = accounts.Where(a => a.AccountNumber.Value.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matchedAccounts, a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "Matching accounts");
        return true;
    }

    private async Task<bool> TodayTransactionsAsync()
    {
        ConsoleHelper.PrintHeader("Today's Transactions");
        IReadOnlyList<Transaction> transactions = await _transactionService.ListTodayAsync();
        MenuHelper.BrowsePaged(transactions, t => $"{t.TransactionDate:HH:mm} - {t.TransactionType} - {t.Amount.Amount:0.00} - balance after {t.BalanceAfter.Amount:0.00} - {t.Reference}", "Today's transactions");
        return true;
    }
}
