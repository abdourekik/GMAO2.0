namespace Audit.Domain.Enums;

public enum ActionType
{
    Create = 0,
    Read = 1,
    Update = 2,
    Delete = 3,
    Login = 4,
    Logout = 5,
    Export = 6,
    Import = 7,
    Approve = 8,
    Reject = 9,
    Assign = 10,
    Complete = 11,
    Cancel = 12,
    Archive = 13,
    Restore = 14
}

public enum EntityType
{
    User = 0,
    Equipment = 1,
    WorkOrder = 2,
    Inventory = 3,
    SparePart = 4,
    Document = 5,
    Schedule = 6,
    Tenant = 7,
    Settings = 8,
    Report = 9,
    Notification = 10
}

public enum SecurityEventType
{
    LoginSuccess = 0,
    LoginFailure = 1,
    LogoutSuccess = 2,
    PasswordChange = 3,
    PasswordReset = 4,
    AccessDenied = 5,
    UnauthorizedAccess = 6,
    SuspiciousActivity = 7,
    AccountLocked = 8,
    AccountUnlocked = 9,
    TwoFactorEnabled = 10,
    TwoFactorDisabled = 11,
    TokenExpired = 12,
    InvalidToken = 13
}

public enum Severity
{
    Info = 0,
    Warning = 1,
    Error = 2,
    Critical = 3
}
