namespace Tenant.API.Models;

public class TenantStatsResponse
{
    public int TotalTenants { get; set; }
    public int ActiveTenants { get; set; }
    public int SuspendedTenants { get; set; }
    public int InactiveTenants { get; set; }
    public int TrialTenants { get; set; }
    public int ExpiredTenants { get; set; }
    public int PendingSetupTenants { get; set; }

    // By plan
    public int FreePlanCount { get; set; }
    public int StarterPlanCount { get; set; }
    public int ProfessionalPlanCount { get; set; }
    public int EnterprisePlanCount { get; set; }
    public int CustomPlanCount { get; set; }

    // Users across all tenants
    public int TotalActiveUsers { get; set; }
    public int TotalEquipment { get; set; }
    public int TotalWorkOrders { get; set; }
}
