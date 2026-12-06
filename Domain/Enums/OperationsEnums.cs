namespace BankManagementSystem.Domain.Enums;

public enum ApprovalRequestStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum BranchShiftType
{
    Morning = 0,
    Evening = 1,
    Night = 2
}

public enum BranchShiftStatus
{
    Scheduled = 0,
    Completed = 1,
    Cancelled = 2
}

public enum DocumentExpiryAlertStatus
{
    Pending = 0,
    Notified = 1,
    Expired = 2
}

public enum BackupStatus
{
    Success = 0,
    Failed = 1,
    Running = 2
}

public enum SystemLogLevel
{
    Info = 0,
    Warning = 1,
    Error = 2
}
