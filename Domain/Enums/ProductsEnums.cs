namespace BankManagementSystem.Domain.Enums;

public enum SalaryDeductionStatus
{
    Active = 0,
    Completed = 1,
    Suspended = 2
}

public enum MortgageStatus
{
    Active = 0,
    PaidOff = 1,
    Defaulted = 2
}

public enum MortgagePaymentStatus
{
    Pending = 0,
    Paid = 1,
    Overdue = 2
}

public enum CreditCardStatus
{
    Active = 0,
    Blocked = 1,
    Closed = 2
}

public enum CreditCardTransactionType
{
    Purchase = 0,
    Refund = 1,
    Payment = 2,
    Fee = 3
}

public enum CreditCardTransactionStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2
}

public enum RewardPointStatus
{
    Active = 0,
    Redeemed = 1,
    Expired = 2
}

public enum JointPermissionLevel
{
    ViewOnly = 0,
    WithdrawUpToLimit = 1,
    Full = 2
}

public enum MinorAccountStatus
{
    Active = 0,
    Suspended = 1,
    Closed = 2
}

public enum GuardianConsentStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum ConditionalPaymentStatus
{
    Active = 0,
    Paused = 1,
    Completed = 2,
    Failed = 3
}

public enum ConditionalType
{
    BalanceAbove = 0,
    SalaryReceived = 1
}

public enum FundRiskLevel
{
    Low = 0,
    Medium = 1,
    High = 2
}

public enum FundStatus
{
    Active = 0,
    Closed = 1
}

public enum FundTransactionType
{
    Buy = 0,
    Sell = 1
}

public enum FundTransactionStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2
}

public enum InsurancePolicyType
{
    Life = 0,
    LoanProtection = 1,
    Property = 2
}

public enum InsurancePolicyStatus
{
    Active = 0,
    Expired = 1,
    Cancelled = 2,
    Claimed = 3
}

public enum InsurancePremiumFrequency
{
    Monthly = 0,
    Quarterly = 1,
    Yearly = 2
}

public enum InsurancePremiumStatus
{
    Pending = 0,
    Paid = 1,
    Overdue = 2
}

public enum InsuranceClaimStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Paid = 3
}

public enum AccrualFrequency
{
    Unspecified = 0,
    Daily = 1,
    Weekly = 2,
    Monthly = 3
}
