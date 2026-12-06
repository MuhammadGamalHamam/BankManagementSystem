namespace BankManagementSystem.Domain.Enums;

public enum NotificationChannel
{
    InApp = 0,
    Sms = 1,
    Email = 2,
    Push = 3
}

public enum SupportTicketCategory
{
    Account = 0,
    Card = 1,
    Loan = 2,
    Transfer = 3,
    Other = 4
}

public enum SupportTicketPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Urgent = 3
}

public enum SupportTicketStatus
{
    Open = 0,
    InProgress = 1,
    WaitingCustomer = 2,
    Closed = 3
}

public enum SmartAlertType
{
    LowBalance = 0,
    InstallmentDue = 1,
    DepositMaturing = 2,
    Offer = 3
}

public enum FinancialStatementType
{
    IncomeStatement = 0,
    BalanceSheet = 1
}

public enum FinancialStatementStatus
{
    Draft = 0,
    Final = 1
}

public enum LiquidityForecastStatus
{
    Draft = 0,
    Approved = 1
}

public enum RegulatoryReportStatus
{
    Draft = 0,
    Submitted = 1
}
