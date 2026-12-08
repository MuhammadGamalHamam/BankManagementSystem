using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Interfaces;

public interface IReadRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> FindAsync(Func<T, bool> predicate, CancellationToken cancellationToken = default);
}

public interface IWriteRepository<T> where T : BaseEntity
{
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : BaseEntity
{
}

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> SearchAsync(string term, CancellationToken cancellationToken = default);
}

public interface IAccountRepository : IRepository<Account>
{
    Task<Account?> GetByNumberAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default);
}

public interface IInsuranceClaimRepository : IRepository<InsuranceClaim>
{
    Task<int> GetNextClaimNumberAsync(CancellationToken cancellationToken = default);
}

public interface IUnitOfWork : IDisposable
{
    IRepository<Branch> Branches { get; }
    IRepository<Employee> Employees { get; }
    ICustomerRepository Customers { get; }
    IAccountRepository Accounts { get; }
    IRepository<Transaction> Transactions { get; }
    IRepository<Transfer> Transfers { get; }
    IRepository<Card> Cards { get; }
    IRepository<Loan> Loans { get; }
    IRepository<LoanPayment> LoanPayments { get; }
    IRepository<TermDeposit> TermDeposits { get; }
    IRepository<Beneficiary> Beneficiaries { get; }
    IRepository<StandingOrder> StandingOrders { get; }
    IRepository<Cheque> Cheques { get; }
    IRepository<Fee> Fees { get; }
    IRepository<AppUser> AppUsers { get; }
    IRepository<CustomerDocument> CustomerDocuments { get; }
    IRepository<InterestAccrual> InterestAccruals { get; }
    IRepository<ExchangeRate> ExchangeRates { get; }
    IRepository<ATM> ATMs { get; }
    IRepository<ATMTransaction> ATMTransactions { get; }
    IRepository<CustomerComplaint> CustomerComplaints { get; }
    IRepository<ServiceRequest> ServiceRequests { get; }
    IRepository<VaultTransaction> VaultTransactions { get; }
    IRepository<StaffLeave> StaffLeaves { get; }
    IRepository<Payroll> Payrolls { get; }
    IRepository<AuditLog> AuditLogs { get; }
    IRepository<Notification> Notifications { get; }
    IRepository<Message> Messages { get; }
    IRepository<LoanCollateral> LoanCollaterals { get; }
    IRepository<CreditScore> CreditScores { get; }
    IRepository<JointAccount> JointAccounts { get; }
    IRepository<ScheduledPayment> ScheduledPayments { get; }
    IRepository<InternationalTransfer> InternationalTransfers { get; }
    IRepository<ForeignExchangeTransaction> ForeignExchangeTransactions { get; }
    IRepository<BankGuarantee> BankGuarantees { get; }
    IRepository<SafeDepositBox> SafeDepositBoxes { get; }
    IRepository<DebitAuthorization> DebitAuthorizations { get; }
    IRepository<KYCReview> KYCReviews { get; }
    IRepository<LoanRestructure> LoanRestructures { get; }
    IRepository<CardDispute> CardDisputes { get; }
    IRepository<InterestRateTier> InterestRateTiers { get; }
    IRepository<BranchCashLimit> BranchCashLimits { get; }
    IRepository<CustomerSegment> CustomerSegments { get; }
    IRepository<CustomerSegmentAssignment> CustomerSegmentAssignments { get; }
    IRepository<AccountStatement> AccountStatements { get; }
    IRepository<DirectDebit> DirectDebits { get; }
    IRepository<OverdraftFacility> OverdraftFacilities { get; }
    IRepository<LoanApplication> LoanApplications { get; }
    IRepository<CardTransaction> CardTransactions { get; }
    IRepository<WireTransfer> WireTransfers { get; }
    IRepository<MobileBankingSession> MobileBankingSessions { get; }
    IRepository<AccountFreeze> AccountFreezes { get; }
    IRepository<FraudAlert> FraudAlerts { get; }
    IRepository<InterestRateChange> InterestRateChanges { get; }
    IRepository<BranchTarget> BranchTargets { get; }
    IRepository<CustomerNote> CustomerNotes { get; }
    IRepository<DocumentVerification> DocumentVerifications { get; }
    IRepository<SmsLog> SmsLogs { get; }
    IRepository<ChequeBook> ChequeBooks { get; }
    IRepository<TermDepositRateTier> TermDepositRateTiers { get; }
    IRepository<SalaryDeductionSchedule> SalaryDeductionSchedules { get; }
    IRepository<Mortgage> Mortgages { get; }
    IRepository<MortgagePayment> MortgagePayments { get; }
    IRepository<CreditCard> CreditCards { get; }
    IRepository<CreditCardTransaction> CreditCardTransactions { get; }
    IRepository<RewardPoint> RewardPoints { get; }
    IRepository<JointAccountPermission> JointAccountPermissions { get; }
    IRepository<MinorAccount> MinorAccounts { get; }
    IRepository<GuardianConsent> GuardianConsents { get; }
    IRepository<ConditionalScheduledPayment> ConditionalScheduledPayments { get; }
    IRepository<InvestmentFund> InvestmentFunds { get; }
    IRepository<FundHolding> FundHoldings { get; }
    IRepository<FundTransaction> FundTransactions { get; }
    IRepository<InsurancePolicy> InsurancePolicies { get; }
    IRepository<InsurancePremium> InsurancePremiums { get; }
    IInsuranceClaimRepository InsuranceClaims { get; }
    IRepository<InstantPayment> InstantPayments { get; }
    IRepository<PaymentLink> PaymentLinks { get; }
    IRepository<MerchantDebitMandate> MerchantDebitMandates { get; }
    IRepository<BulkPayrollBatch> BulkPayrollBatches { get; }
    IRepository<BulkPayrollItem> BulkPayrollItems { get; }
    IRepository<TransferTrackingEvent> TransferTrackingEvents { get; }
    IRepository<EWallet> EWallets { get; }
    IRepository<EWalletTransaction> EWalletTransactions { get; }
    IRepository<CardlessWithdrawal> CardlessWithdrawals { get; }
    IRepository<OtpCode> OtpCodes { get; }
    IRepository<TrustedDevice> TrustedDevices { get; }
    IRepository<FraudRule> FraudRules { get; }
    IRepository<FraudRuleEvaluation> FraudRuleEvaluations { get; }
    IRepository<AmlAlert> AmlAlerts { get; }
    IRepository<AmlReport> AmlReports { get; }
    IRepository<RiskProfile> RiskProfiles { get; }
    IRepository<LoginAlert> LoginAlerts { get; }
    IRepository<NotificationPreference> NotificationPreferences { get; }
    IRepository<SupportTicket> SupportTickets { get; }
    IRepository<SupportTicketMessage> SupportTicketMessages { get; }
    IRepository<SmartAlert> SmartAlerts { get; }
    IRepository<FinancialStatement> FinancialStatements { get; }
    IRepository<CustomerAnalytics> CustomerAnalytics { get; }
    IRepository<LiquidityForecast> LiquidityForecasts { get; }
    IRepository<RegulatoryReport> RegulatoryReports { get; }
    IRepository<Permission> Permissions { get; }
    IRepository<RolePermission> RolePermissions { get; }
    IRepository<ApprovalWorkflow> ApprovalWorkflows { get; }
    IRepository<ApprovalRequest> ApprovalRequests { get; }
    IRepository<BranchShift> BranchShifts { get; }
    IRepository<BranchCashForecast> BranchCashForecasts { get; }
    IRepository<ComplaintEscalation> ComplaintEscalations { get; }
    IRepository<DocumentExpiryAlert> DocumentExpiryAlerts { get; }
    IRepository<EmployeePerformanceReview> EmployeePerformanceReviews { get; }
    IRepository<BackupJob> BackupJobs { get; }
    IRepository<BackupHistory> BackupHistory { get; }
    IRepository<SystemLog> SystemLogs { get; }
    IRepository<PerformanceMetric> PerformanceMetrics { get; }
    IRepository<TaxDeduction> TaxDeductions { get; }
















    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
