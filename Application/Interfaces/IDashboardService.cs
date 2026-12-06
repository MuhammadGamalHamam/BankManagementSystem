using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IDashboardService
{
    Task<decimal> TotalBalanceAsync(CancellationToken cancellationToken = default);
    Task<decimal> TotalDepositsTodayAsync(CancellationToken cancellationToken = default);
    Task<decimal> TotalWithdrawalsTodayAsync(CancellationToken cancellationToken = default);
    Task<int> ActiveLoansCountAsync(CancellationToken cancellationToken = default);
    Task<int> OverdueInstallmentsCountAsync(CancellationToken cancellationToken = default);
    Task<int> PendingLoansCountAsync(CancellationToken cancellationToken = default);
    Task<int> ActiveCardsCountAsync(CancellationToken cancellationToken = default);
    Task<int> PendingComplaintsCountAsync(CancellationToken cancellationToken = default);
    Task<int> PendingServiceRequestsCountAsync(CancellationToken cancellationToken = default);
    Task<int> UnreadMessagesCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<int> PendingLeavesCountAsync(CancellationToken cancellationToken = default);
    Task<int> PayrollUnpaidThisMonthCountAsync(CancellationToken cancellationToken = default);
    Task<int> LowCashATMsCountAsync(CancellationToken cancellationToken = default);
    Task<decimal> TotalFeesThisMonthAsync(CancellationToken cancellationToken = default);
    Task<int> PendingKycReviewsCountAsync(CancellationToken cancellationToken = default);
    Task<int> OpenDisputesCountAsync(CancellationToken cancellationToken = default);
    Task<int> PendingRestructuresCountAsync(CancellationToken cancellationToken = default);
    Task<int> PendingInternationalTransfersCountAsync(CancellationToken cancellationToken = default);
    Task<int> RentedSafeBoxesCountAsync(CancellationToken cancellationToken = default);
    Task<int> ActiveGuaranteesCountAsync(CancellationToken cancellationToken = default);
    Task<int> ExpiringGuaranteesCountAsync(CancellationToken cancellationToken = default);
    Task<int> ScheduledPaymentsDueCountAsync(CancellationToken cancellationToken = default);
    Task<int> JointAccountsCountAsync(CancellationToken cancellationToken = default);
    Task<double> AverageCreditScoreAsync(CancellationToken cancellationToken = default);
    Task<int> PendingLoanApplicationsCountAsync(CancellationToken cancellationToken = default);
    Task<int> ActiveAccountFreezesCountAsync(CancellationToken cancellationToken = default);
    Task<int> OpenFraudAlertsCountAsync(CancellationToken cancellationToken = default);
    Task<int> DirectDebitsDueCountAsync(CancellationToken cancellationToken = default);
    Task<int> StatementsGeneratedThisMonthCountAsync(CancellationToken cancellationToken = default);
    Task<int> ActiveOverdraftFacilitiesCountAsync(CancellationToken cancellationToken = default);
    Task<int> PendingDocumentVerificationsCountAsync(CancellationToken cancellationToken = default);
    Task<int> FailedSmsThisMonthCountAsync(CancellationToken cancellationToken = default);
    Task<int> MobileLoginsTodayCountAsync(CancellationToken cancellationToken = default);
    Task<int> TaxDeductedThisYearCountAsync(CancellationToken cancellationToken = default);
Task<int> ActiveMortgagesCountAsync(CancellationToken cancellationToken = default);
Task<int> ActiveCreditCardsCountAsync(CancellationToken cancellationToken = default);
Task<decimal> TotalFundValueAsync(CancellationToken cancellationToken = default);
Task<int> ActiveInsurancePoliciesCountAsync(CancellationToken cancellationToken = default);
Task<int> PendingGuardianConsentsCountAsync(CancellationToken cancellationToken = default);
Task<int> ActiveTermDepositRateTiersCountAsync(CancellationToken cancellationToken = default);

Task<int> PendingInstantPaymentsCountAsync(CancellationToken cancellationToken = default);
Task<int> ActivePaymentLinksCountAsync(CancellationToken cancellationToken = default);
Task<decimal> TotalEWalletBalanceAsync(CancellationToken cancellationToken = default);
Task<int> PendingCardlessWithdrawalsCountAsync(CancellationToken cancellationToken = default);
Task<int> PendingBulkPayrollBatchesCountAsync(CancellationToken cancellationToken = default);
Task<int> ActiveMerchantMandatesCountAsync(CancellationToken cancellationToken = default);

Task<int> OpenAmlAlertsCountAsync(CancellationToken cancellationToken = default);
Task<int> ActiveFraudRulesCountAsync(CancellationToken cancellationToken = default);
Task<int> TriggeredFraudEvaluationsCountAsync(CancellationToken cancellationToken = default);
Task<int> TrustedDevicesCountAsync(CancellationToken cancellationToken = default);
Task<int> HighRiskCustomersCountAsync(CancellationToken cancellationToken = default);
Task<int> PendingOtpCodesCountAsync(CancellationToken cancellationToken = default);

Task<int> OpenSupportTicketsCountAsync(CancellationToken cancellationToken = default);
Task<int> UnreadSmartAlertsCountAsync(CancellationToken cancellationToken = default);
Task<int> HighChurnRiskCustomersCountAsync(CancellationToken cancellationToken = default);
Task<int> SubmittedRegulatoryReportsCountAsync(CancellationToken cancellationToken = default);
Task<int> FinancialStatementsThisYearCountAsync(CancellationToken cancellationToken = default);

Task<int> PendingApprovalRequestsCountAsync(CancellationToken cancellationToken = default);
Task<int> ActivePermissionsCountAsync(CancellationToken cancellationToken = default);
Task<int> FailedBackupsCountAsync(CancellationToken cancellationToken = default);
Task<int> ErrorSystemLogsCountAsync(CancellationToken cancellationToken = default);

}
