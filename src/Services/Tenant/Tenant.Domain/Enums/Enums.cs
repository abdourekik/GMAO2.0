namespace Tenant.Domain.Enums;

public enum TenantStatus
{
    Active = 0,
    Suspended = 1,
    Inactive = 2,
    Trial = 3,
    Expired = 4,
    PendingSetup = 5
}

public enum SubscriptionPlan
{
    Free = 0,
    Starter = 1,
    Professional = 2,
    Enterprise = 3,
    Custom = 4
}

public enum IndustryType
{
    Manufacturing = 0,
    Healthcare = 1,
    Education = 2,
    Retail = 3,
    Construction = 4,
    Transportation = 5,
    Energy = 6,
    Hospitality = 7,
    Government = 8,
    Other = 9
}

public enum TenantFeature
{
    Analytics = 0,
    Reporting = 1,
    MobileApp = 2,
    ApiAccess = 3,
    CustomBranding = 4,
    AdvancedWorkflows = 5,
    MultiLocation = 6,
    DataExport = 7,
    SSOIntegration = 8,
    AuditLogs = 10
}
