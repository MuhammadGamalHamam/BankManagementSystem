namespace BankManagementSystem.Domain.Enums;

public enum FraudRuleType
{
    AmountThreshold = 0,
    Velocity = 1,
    NewDevice = 2,
    UnusualHour = 3
}

public enum FraudRuleAction
{
    AlertOnly = 0,
    Block = 1
}

public enum AmlAlertStatus
{
    Open = 0,
    UnderReview = 1,
    Reported = 2,
    Closed = 3
}

public enum RiskLevel
{
    Low = 0,
    Medium = 1,
    High = 2
}

public enum LoginAlertStatus
{
    New = 0,
    Acknowledged = 1,
    Suspicious = 2
}
