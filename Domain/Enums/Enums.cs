namespace BankManagementSystem.Domain.Enums;

public enum EmployeeJob
{
    Manager = 0,
    Teller = 1,
    LoanOfficer = 2,
    CustomerService = 3,
    Auditor = 4
}

public enum CustomerType
{
    Individual = 0,
    Corporate = 1
}

public enum KYCStatus
{
    Pending = 0,
    Verified = 1,
    Rejected = 2
}

public enum AccountType
{
    Savings = 0,
    Checking = 1,
    FixedDeposit = 2
}

public enum AccountStatus
{
    Active = 0,
    Frozen = 1,
    Closed = 2
}

public enum TransactionType
{
    Deposit = 0,
    Withdrawal = 1,
    TransferIn = 2,
    TransferOut = 3,
    Interest = 4,
    Fee = 5
}

public enum TransferStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2
}

public enum CardType
{
    Debit = 0,
    Credit = 1
}

public enum CardStatus
{
    Active = 0,
    Blocked = 1,
    Expired = 2
}

public enum LoanType
{
    Personal = 0,
    Mortgage = 1,
    Auto = 2,
    Business = 3
}

public enum LoanStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Active = 3,
    Closed = 4,
    Defaulted = 5
}

public enum LoanPaymentStatus
{
    Pending = 0,
    Paid = 1,
    Overdue = 2
}

public enum TermDepositStatus
{
    Active = 0,
    Matured = 1,
    Closed = 2,
    EarlyWithdrawn = 3
}

public enum StandingOrderFrequency
{
    Weekly = 0,
    Monthly = 1
}

public enum ChequeStatus
{
    Issued = 0,
    Cleared = 1,
    Bounced = 2,
    Cancelled = 3
}

public enum FeeType
{
    AccountMaintenance = 0,
    Transfer = 1,
    CardReplacement = 2,
    LatePayment = 3,
    Other = 4
}

public enum UserRole
{
    Admin = 0,
    Manager = 1,
    Teller = 2,
    Auditor = 3,
    Customer = 4
}

public enum DocumentType
{
    NationalId = 0,
    Passport = 1,
    UtilityBill = 2,
    CommercialRegister = 3
}

public enum DocumentStatus
{
    Pending = 0,
    Verified = 1,
    Rejected = 2
}

public enum ATMStatus
{
    Active = 0,
    OutOfService = 1,
    OutOfCash = 2
}

public enum ATMTransactionType
{
    Withdrawal = 0,
    Deposit = 1,
    BalanceInquiry = 2
}

public enum ComplaintStatus
{
    Open = 0,
    Investigating = 1,
    Resolved = 2,
    Closed = 3
}

public enum ServiceRequestType
{
    NewCard = 0,
    ChequeBook = 1,
    Statement = 2,
    LimitIncrease = 3,
    Other = 4
}

public enum ServiceRequestStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Completed = 3
}

public enum VaultTransactionType
{
    CashIn = 0,
    CashOut = 1
}

public enum LeaveType
{
    Annual = 0,
    Sick = 1,
    Unpaid = 2,
    Emergency = 3
}

public enum LeaveStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Cancelled = 3
}

public enum AuditAction
{
    Created = 0,
    Updated = 1,
    Deleted = 2,
    Restored = 3,
    Cancelled = 4,
    Paid = 5,
    Approved = 6,
    Rejected = 7,
    Login = 8,
    Logout = 9
}

public enum CollateralType
{
    Property = 0,
    Vehicle = 1,
    Deposit = 2,
    Gold = 3
}

public enum CollateralStatus
{
    Active = 0,
    Released = 1,
    Seized = 2
}

public enum CreditScoreProvider
{
    Internal = 0,
    CreditBureau = 1
}

public enum Relationship
{
    Spouse = 0,
    Parent = 1,
    Child = 2,
    Partner = 3
}

public enum ScheduledPaymentStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Cancelled = 3
}

public enum InternationalTransferStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Completed = 3
}

public enum GuaranteeType
{
    BidBond = 0,
    PerformanceBond = 1,
    PaymentGuarantee = 2
}

public enum GuaranteeStatus
{
    Active = 0,
    Expired = 1,
    Called = 2,
    Released = 3
}

public enum BoxSize
{
    Small = 0,
    Medium = 1,
    Large = 2
}

public enum BoxStatus
{
    Rented = 0,
    Available = 1,
    Closed = 2
}

public enum DebitFrequency
{
    Daily = 0,
    Weekly = 1,
    Monthly = 2
}

public enum KYCReviewType
{
    Initial = 0,
    Periodic = 1,
    Triggered = 2
}

public enum KYCReviewStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum RestructureStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum DisputeReason
{
    Fraud = 0,
    Duplicate = 1,
    NotReceived = 2,
    Other = 3
}

public enum DisputeStatus
{
    Open = 0,
    Investigating = 1,
    Resolved = 2,
    Closed = 3
}


public enum AccountStatementStatus
{
    Generated = 0,
    Sent = 1
}

public enum DirectDebitFrequency
{
    Monthly = 0,
    Weekly = 1
}

public enum DirectDebitStatus
{
    Active = 0,
    Paused = 1,
    Cancelled = 2
}

public enum OverdraftFacilityStatus
{
    Active = 0,
    Expired = 1,
    Revoked = 2
}

public enum LoanApplicationStatus
{
    Submitted = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3
}

public enum CardTransactionStatus
{
    Completed = 0,
    Declined = 1,
    Refunded = 2
}

public enum WireTransferStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Completed = 3
}

public enum MobileSessionStatus
{
    Active = 0,
    Ended = 1,
    Blocked = 2
}

public enum AccountFreezeStatus
{
    Active = 0,
    Released = 1
}

public enum FraudAlertType
{
    UnusualAmount = 0,
    MultipleFailedLogins = 1,
    NewDevice = 2,
    ForeignCountry = 3
}

public enum FraudAlertStatus
{
    Open = 0,
    Investigating = 1,
    Resolved = 2,
    Dismissed = 3
}

public enum InterestRateChangeType
{
    Savings = 0,
    Loan = 1,
    TermDeposit = 2
}

public enum CustomerNoteCategory
{
    General = 0,
    Complaint = 1,
    FollowUp = 2
}

public enum DocumentVerificationStatus
{
    Pending = 0,
    Verified = 1,
    Rejected = 2
}

public enum SmsStatus
{
    Sent = 0,
    Failed = 1,
    Delivered = 2
}

public enum SmsPurpose
{
    OTP = 0,
    Alert = 1,
    Marketing = 2
}

public enum ChequeBookStatus
{
    Issued = 0,
    Active = 1,
    Exhausted = 2,
    Cancelled = 3
}

public enum TaxDeductionStatus
{
    Deducted = 0,
    Refunded = 1
}
