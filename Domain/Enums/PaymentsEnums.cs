namespace BankManagementSystem.Domain.Enums;

public enum InstantPaymentStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2
}

public enum PaymentLinkStatus
{
    Active = 0,
    Paid = 1,
    Expired = 2,
    Cancelled = 3
}

public enum MerchantMandateStatus
{
    Active = 0,
    Paused = 1,
    Cancelled = 2
}

public enum BulkPayrollStatus
{
    Pending = 0,
    Processing = 1,
    Completed = 2,
    Failed = 3
}

public enum BulkPayrollItemStatus
{
    Pending = 0,
    Paid = 1,
    Failed = 2
}

public enum TransferTrackingStatus
{
    Sent = 0,
    InTransit = 1,
    Delivered = 2,
    Held = 3
}

public enum EWalletStatus
{
    Active = 0,
    Blocked = 1,
    Closed = 2
}

public enum EWalletTransactionType
{
    TopUp = 0,
    Payment = 1,
    Transfer = 2,
    Refund = 3
}

public enum CardlessWithdrawalStatus
{
    Pending = 0,
    Redeemed = 1,
    Expired = 2,
    Cancelled = 3
}
