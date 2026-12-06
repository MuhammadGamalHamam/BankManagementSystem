using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IRepository<Transaction> _transactions;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Loan> _loans;
    private readonly IRepository<LoanPayment> _loanPayments;
    private readonly IRepository<Card> _cards;
    private readonly IRepository<CustomerComplaint> _complaints;
    private readonly IRepository<ServiceRequest> _requests;
    private readonly IRepository<Message> _messages;
    private readonly IRepository<StaffLeave> _leaves;
    private readonly IRepository<Payroll> _payrolls;
    private readonly IRepository<ATM> _atms;
    private readonly IRepository<Fee> _fees;
    private readonly IRepository<KYCReview> _kycReviews;
    private readonly IRepository<CardDispute> _disputes;
    private readonly IRepository<LoanRestructure> _restructures;
    private readonly IRepository<InternationalTransfer> _internationalTransfers;
    private readonly IRepository<SafeDepositBox> _safeBoxes;
    private readonly IRepository<BankGuarantee> _guarantees;
    private readonly IRepository<ScheduledPayment> _scheduledPayments;
    private readonly IRepository<JointAccount> _jointAccounts;
    private readonly IRepository<CreditScore> _creditScores;
    private readonly IRepository<LoanApplication> _loanApplications;
    private readonly IRepository<AccountFreeze> _accountFreezes;
    private readonly IRepository<FraudAlert> _fraudAlerts;
    private readonly IRepository<DirectDebit> _directDebits;
    private readonly IRepository<AccountStatement> _accountStatements;
    private readonly IRepository<OverdraftFacility> _overdraftFacilities;
    private readonly IRepository<DocumentVerification> _documentVerifications;
    private readonly IRepository<SmsLog> _smsLogs;
    private readonly IRepository<MobileBankingSession> _mobileSessions;
    private readonly IRepository<TaxDeduction> _taxDeductions;
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IRepository<Transaction> transactions, IAccountRepository accounts, IRepository<Loan> loans, IRepository<LoanPayment> loanPayments, IRepository<Card> cards, IRepository<CustomerComplaint> complaints, IRepository<ServiceRequest> requests, IRepository<Message> messages, IRepository<StaffLeave> leaves, IRepository<Payroll> payrolls, IRepository<ATM> atms, IRepository<Fee> fees, IRepository<KYCReview> kycReviews, IRepository<CardDispute> disputes, IRepository<LoanRestructure> restructures, IRepository<InternationalTransfer> internationalTransfers, IRepository<SafeDepositBox> safeBoxes, IRepository<BankGuarantee> guarantees, IRepository<ScheduledPayment> scheduledPayments, IRepository<JointAccount> jointAccounts, IRepository<CreditScore> creditScores, IRepository<LoanApplication> loanApplications, IRepository<AccountFreeze> accountFreezes, IRepository<FraudAlert> fraudAlerts, IRepository<DirectDebit> directDebits, IRepository<AccountStatement> accountStatements, IRepository<OverdraftFacility> overdraftFacilities, IRepository<DocumentVerification> documentVerifications, IRepository<SmsLog> smsLogs, IRepository<MobileBankingSession> mobileSessions, IRepository<TaxDeduction> taxDeductions, IUnitOfWork unitOfWork)
    {
        _transactions = transactions;
        _accounts = accounts;
        _loans = loans;
        _loanPayments = loanPayments;
        _cards = cards;
        _complaints = complaints;
        _requests = requests;
        _messages = messages;
        _leaves = leaves;
        _payrolls = payrolls;
        _atms = atms;
        _fees = fees;
        _kycReviews = kycReviews;
        _disputes = disputes;
        _restructures = restructures;
        _internationalTransfers = internationalTransfers;
        _safeBoxes = safeBoxes;
        _guarantees = guarantees;
        _scheduledPayments = scheduledPayments;
        _jointAccounts = jointAccounts;
        _creditScores = creditScores;
        _loanApplications = loanApplications;
        _accountFreezes = accountFreezes;
        _fraudAlerts = fraudAlerts;
        _directDebits = directDebits;
        _accountStatements = accountStatements;
        _overdraftFacilities = overdraftFacilities;
        _documentVerifications = documentVerifications;
        _smsLogs = smsLogs;
        _mobileSessions = mobileSessions;
        _taxDeductions = taxDeductions;
        _unitOfWork = unitOfWork;
    }

    public async Task<decimal> TotalBalanceAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Account> accounts = await _accounts.FindAsync(a => a.Status == AccountStatus.Active, cancellationToken);
        return accounts.Sum(a => a.Balance.Amount);
    }

    public async Task<decimal> TotalDepositsTodayAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> deposits = await _transactions.FindAsync(
            t => t.TransactionType == TransactionType.Deposit && t.TransactionDate.Date == DateTime.Today, cancellationToken);
        return deposits.Sum(t => t.Amount.Amount);
    }

    public async Task<decimal> TotalWithdrawalsTodayAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> withdrawals = await _transactions.FindAsync(
            t => t.TransactionType == TransactionType.Withdrawal && t.TransactionDate.Date == DateTime.Today, cancellationToken);
        return withdrawals.Sum(t => t.Amount.Amount);
    }

    public async Task<int> ActiveLoansCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Loan> loans = await _loans.FindAsync(l => l.Status == LoanStatus.Active, cancellationToken);
        return loans.Count;
    }

    public async Task<int> OverdueInstallmentsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanPayment> payments = await _loanPayments.FindAsync(
            p => p.Status == LoanPaymentStatus.Overdue || (p.Status == LoanPaymentStatus.Pending && p.DueDate.Date < DateTime.Today), cancellationToken);
        return payments.Count;
    }

    public async Task<int> PendingLoansCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Loan> loans = await _loans.FindAsync(l => l.Status == LoanStatus.Pending, cancellationToken);
        return loans.Count;
    }

    public async Task<int> ActiveCardsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Card> cards = await _cards.FindAsync(c => c.Status == CardStatus.Active, cancellationToken);
        return cards.Count;
    }

    public async Task<int> PendingComplaintsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerComplaint> complaints = await _complaints.FindAsync(c => c.Status == ComplaintStatus.Open, cancellationToken);
        return complaints.Count;
    }

    public async Task<int> PendingServiceRequestsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ServiceRequest> requests = await _requests.FindAsync(r => r.Status == ServiceRequestStatus.Pending, cancellationToken);
        return requests.Count;
    }

    public async Task<int> UnreadMessagesCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Message> messages = await _messages.FindAsync(m => m.ReceiverUserId == userId && !m.IsRead, cancellationToken);
        return messages.Count;
    }

    public async Task<int> PendingLeavesCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<StaffLeave> leaves = await _leaves.FindAsync(l => l.Status == LeaveStatus.Pending, cancellationToken);
        return leaves.Count;
    }

    public async Task<int> PayrollUnpaidThisMonthCountAsync(CancellationToken cancellationToken = default)
    {
        string month = DateTime.Today.ToString("yyyy-MM");
        IReadOnlyList<Payroll> payrolls = await _payrolls.FindAsync(p => p.Month == month && !p.IsPaid, cancellationToken);
        return payrolls.Count;
    }

    public async Task<int> LowCashATMsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ATM> atms = await _atms.FindAsync(a => a.CashAvailable < 50000, cancellationToken);
        return atms.Count;
    }

    public async Task<decimal> TotalFeesThisMonthAsync(CancellationToken cancellationToken = default)
    {
        string month = DateTime.Today.ToString("yyyy-MM");
        IReadOnlyList<Fee> fees = await _fees.FindAsync(f => f.FeeDate.ToString("yyyy-MM") == month, cancellationToken);
        return fees.Sum(f => f.Amount);
    }

    public async Task<int> PendingKycReviewsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KYCReview> reviews = await _kycReviews.FindAsync(r => r.Status == KYCReviewStatus.Pending, cancellationToken);
        return reviews.Count;
    }

    public async Task<int> OpenDisputesCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardDispute> disputes = await _disputes.FindAsync(d => d.Status == DisputeStatus.Open || d.Status == DisputeStatus.Investigating, cancellationToken);
        return disputes.Count;
    }

    public async Task<int> PendingRestructuresCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanRestructure> restructures = await _restructures.FindAsync(r => r.Status == RestructureStatus.Pending, cancellationToken);
        return restructures.Count;
    }

    public async Task<int> PendingInternationalTransfersCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InternationalTransfer> transfers = await _internationalTransfers.FindAsync(t => t.Status == InternationalTransferStatus.Pending, cancellationToken);
        return transfers.Count;
    }

    public async Task<int> RentedSafeBoxesCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SafeDepositBox> boxes = await _safeBoxes.FindAsync(b => b.Status == BoxStatus.Rented, cancellationToken);
        return boxes.Count;
    }

    public async Task<int> ActiveGuaranteesCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BankGuarantee> guarantees = await _guarantees.FindAsync(g => g.Status == GuaranteeStatus.Active, cancellationToken);
        return guarantees.Count;
    }

    public async Task<int> ExpiringGuaranteesCountAsync(CancellationToken cancellationToken = default)
    {
        DateTime limit = DateTime.Today.AddDays(30);
        IReadOnlyList<BankGuarantee> guarantees = await _guarantees.FindAsync(g => g.Status == GuaranteeStatus.Active && g.ExpiryDate.Date <= limit, cancellationToken);
        return guarantees.Count;
    }

    public async Task<int> ScheduledPaymentsDueCountAsync(CancellationToken cancellationToken = default)
    {
        DateTime limit = DateTime.Today.AddDays(7);
        IReadOnlyList<ScheduledPayment> payments = await _scheduledPayments.FindAsync(p => p.Status == ScheduledPaymentStatus.Pending && p.PaymentDate.Date <= limit, cancellationToken);
        return payments.Count;
    }

    public async Task<int> JointAccountsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccounts.GetAllAsync(cancellationToken);
        return jointAccounts.Count;
    }

    public async Task<double> AverageCreditScoreAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CreditScore> scores = await _creditScores.GetAllAsync(cancellationToken);
        if (scores.Count == 0)
        {
            return 0;
        }

        return scores.Average(s => s.Score);
    }

    public async Task<int> PendingLoanApplicationsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanApplication> applications = await _loanApplications.FindAsync(a => a.Status == LoanApplicationStatus.Submitted || a.Status == LoanApplicationStatus.UnderReview, cancellationToken);
        return applications.Count;
    }

    public async Task<int> ActiveAccountFreezesCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AccountFreeze> freezes = await _accountFreezes.FindAsync(f => f.Status == AccountFreezeStatus.Active, cancellationToken);
        return freezes.Count;
    }

    public async Task<int> OpenFraudAlertsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FraudAlert> alerts = await _fraudAlerts.FindAsync(a => a.Status == FraudAlertStatus.Open || a.Status == FraudAlertStatus.Investigating, cancellationToken);
        return alerts.Count;
    }

    public async Task<int> DirectDebitsDueCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DirectDebit> debits = await _directDebits.FindAsync(d => d.Status == DirectDebitStatus.Active && d.NextDebitDate.Date <= DateTime.Today, cancellationToken);
        return debits.Count;
    }

    public async Task<int> StatementsGeneratedThisMonthCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AccountStatement> statements = await _accountStatements.FindAsync(s => s.GeneratedDate.Year == DateTime.Today.Year && s.GeneratedDate.Month == DateTime.Today.Month, cancellationToken);
        return statements.Count;
    }

    public async Task<int> ActiveOverdraftFacilitiesCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<OverdraftFacility> facilities = await _overdraftFacilities.FindAsync(f => f.Status == OverdraftFacilityStatus.Active, cancellationToken);
        return facilities.Count;
    }

    public async Task<int> PendingDocumentVerificationsCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DocumentVerification> verifications = await _documentVerifications.FindAsync(v => v.Status == DocumentVerificationStatus.Pending, cancellationToken);
        return verifications.Count;
    }

    public async Task<int> FailedSmsThisMonthCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SmsLog> logs = await _smsLogs.FindAsync(l => l.Status == SmsStatus.Failed && l.SentDate.Year == DateTime.Today.Year && l.SentDate.Month == DateTime.Today.Month, cancellationToken);
        return logs.Count;
    }

    public async Task<int> MobileLoginsTodayCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MobileBankingSession> sessions = await _mobileSessions.FindAsync(s => s.LoginDate.Date == DateTime.Today, cancellationToken);
        return sessions.Count;
    }

    public async Task<int> TaxDeductedThisYearCountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TaxDeduction> deductions = await _taxDeductions.FindAsync(t => t.Status == TaxDeductionStatus.Deducted && t.TaxYear == DateTime.Today.Year, cancellationToken);
        return deductions.Count;
    }
public async Task<int> ActiveMortgagesCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<Mortgage> mortgages = await _unitOfWork.Mortgages.FindAsync(m => m.Status == MortgageStatus.Active, cancellationToken);
    return mortgages.Count;
}

public async Task<int> ActiveCreditCardsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<CreditCard> cards = await _unitOfWork.CreditCards.FindAsync(c => c.Status == CreditCardStatus.Active, cancellationToken);
    return cards.Count;
}

public async Task<decimal> TotalFundValueAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<FundHolding> holdings = await _unitOfWork.FundHoldings.GetAllAsync(cancellationToken);
    return holdings.Sum(h => h.CurrentValue);
}

public async Task<int> ActiveInsurancePoliciesCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<InsurancePolicy> policies = await _unitOfWork.InsurancePolicies.FindAsync(p => p.Status == InsurancePolicyStatus.Active, cancellationToken);
    return policies.Count;
}

public async Task<int> PendingGuardianConsentsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<GuardianConsent> consents = await _unitOfWork.GuardianConsents.FindAsync(c => c.Status == GuardianConsentStatus.Pending, cancellationToken);
    return consents.Count;
}

public async Task<int> ActiveTermDepositRateTiersCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<TermDepositRateTier> tiers = await _unitOfWork.TermDepositRateTiers.FindAsync(t => t.IsActive, cancellationToken);
    return tiers.Count;
}

public async Task<int> PendingInstantPaymentsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<InstantPayment> payments = await _unitOfWork.InstantPayments.FindAsync(p => p.Status == InstantPaymentStatus.Pending, cancellationToken);
    return payments.Count;
}

public async Task<int> ActivePaymentLinksCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<PaymentLink> links = await _unitOfWork.PaymentLinks.FindAsync(l => l.Status == PaymentLinkStatus.Active, cancellationToken);
    return links.Count;
}

public async Task<decimal> TotalEWalletBalanceAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<EWallet> wallets = await _unitOfWork.EWallets.GetAllAsync(cancellationToken);
    return wallets.Sum(w => w.Balance.Amount);
}

public async Task<int> PendingCardlessWithdrawalsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<CardlessWithdrawal> withdrawals = await _unitOfWork.CardlessWithdrawals.FindAsync(w => w.Status == CardlessWithdrawalStatus.Pending, cancellationToken);
    return withdrawals.Count;
}

public async Task<int> PendingBulkPayrollBatchesCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<BulkPayrollBatch> batches = await _unitOfWork.BulkPayrollBatches.FindAsync(b => b.Status == BulkPayrollStatus.Pending, cancellationToken);
    return batches.Count;
}

public async Task<int> ActiveMerchantMandatesCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<MerchantDebitMandate> mandates = await _unitOfWork.MerchantDebitMandates.FindAsync(m => m.Status == MerchantMandateStatus.Active, cancellationToken);
    return mandates.Count;
}

public async Task<int> OpenAmlAlertsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<AmlAlert> alerts = await _unitOfWork.AmlAlerts.FindAsync(a => a.Status == AmlAlertStatus.Open, cancellationToken);
    return alerts.Count;
}

public async Task<int> ActiveFraudRulesCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<FraudRule> rules = await _unitOfWork.FraudRules.FindAsync(r => r.IsActive, cancellationToken);
    return rules.Count;
}

public async Task<int> TriggeredFraudEvaluationsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<FraudRuleEvaluation> evaluations = await _unitOfWork.FraudRuleEvaluations.FindAsync(e => e.Triggered, cancellationToken);
    return evaluations.Count;
}

public async Task<int> TrustedDevicesCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<TrustedDevice> devices = await _unitOfWork.TrustedDevices.FindAsync(d => d.IsTrusted, cancellationToken);
    return devices.Count;
}

public async Task<int> HighRiskCustomersCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<RiskProfile> profiles = await _unitOfWork.RiskProfiles.FindAsync(p => p.RiskLevel == RiskLevel.High, cancellationToken);
    return profiles.Count;
}

public async Task<int> PendingOtpCodesCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<OtpCode> codes = await _unitOfWork.OtpCodes.FindAsync(c => !c.IsUsed && c.ExpiryDate > DateTime.UtcNow, cancellationToken);
    return codes.Count;
}

public async Task<int> OpenSupportTicketsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<SupportTicket> tickets = await _unitOfWork.SupportTickets.FindAsync(t => t.Status == SupportTicketStatus.Open, cancellationToken);
    return tickets.Count;
}

public async Task<int> UnreadSmartAlertsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<SmartAlert> alerts = await _unitOfWork.SmartAlerts.FindAsync(a => !a.IsRead, cancellationToken);
    return alerts.Count;
}

public async Task<int> HighChurnRiskCustomersCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<CustomerAnalytics> analytics = await _unitOfWork.CustomerAnalytics.FindAsync(a => a.ChurnRisk == 2, cancellationToken);
    return analytics.Count;
}

public async Task<int> SubmittedRegulatoryReportsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<RegulatoryReport> reports = await _unitOfWork.RegulatoryReports.FindAsync(r => r.Status == RegulatoryReportStatus.Submitted, cancellationToken);
    return reports.Count;
}

public async Task<int> FinancialStatementsThisYearCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<FinancialStatement> statements = await _unitOfWork.FinancialStatements.FindAsync(s => s.GeneratedDate.Year == DateTime.Now.Year, cancellationToken);
    return statements.Count;
}

public async Task<int> PendingApprovalRequestsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<ApprovalRequest> requests = await _unitOfWork.ApprovalRequests.FindAsync(r => r.Status == ApprovalRequestStatus.Pending, cancellationToken);
    return requests.Count;
}

public async Task<int> ActivePermissionsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<Permission> permissions = await _unitOfWork.Permissions.GetAllAsync(cancellationToken);
    return permissions.Count;
}

public async Task<int> FailedBackupsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<BackupHistory> history = await _unitOfWork.BackupHistory.FindAsync(h => h.Status == BackupStatus.Failed, cancellationToken);
    return history.Count;
}

public async Task<int> ErrorSystemLogsCountAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<SystemLog> logs = await _unitOfWork.SystemLogs.FindAsync(l => l.LogLevel == SystemLogLevel.Error, cancellationToken);
    return logs.Count;
}

}
