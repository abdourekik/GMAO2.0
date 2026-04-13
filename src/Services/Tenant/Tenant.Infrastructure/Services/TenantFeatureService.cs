using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Tenant.Domain.Enums;
using Tenant.Infrastructure.Data;

namespace Tenant.Infrastructure.Services;

public class TenantFeatureService : ITenantFeatureService
{
    private readonly TenantDbContext _context;
    private readonly ILogger<TenantFeatureService> _logger;

    public TenantFeatureService(TenantDbContext context, ILogger<TenantFeatureService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> HasFeatureAsync(Guid tenantId, TenantFeature feature)
    {
        var tenant = await _context.Tenants.FindAsync(tenantId);
        if (tenant == null) return false;

        return feature switch
        {
            TenantFeature.Analytics => tenant.EnableAnalytics,
            TenantFeature.Reporting => tenant.EnableReporting,
            TenantFeature.MobileApp => tenant.EnableMobileApp,
            TenantFeature.ApiAccess => tenant.EnableApiAccess,
            TenantFeature.CustomBranding => tenant.EnableCustomBranding,
            TenantFeature.AdvancedWorkflows => tenant.EnableAdvancedWorkflows,
            _ => false
        };
    }

    public async Task<bool> IsWithinLimitsAsync(Guid tenantId, string limitType, int currentValue)
    {
        var tenant = await _context.Tenants.FindAsync(tenantId);
        if (tenant == null) return false;

        return limitType.ToLower() switch
        {
            "users" => currentValue < tenant.MaxUsers,
            "equipment" => currentValue < tenant.MaxEquipment,
            "workorders" => currentValue < tenant.MaxWorkOrders,
            _ => true
        };
    }

    public async Task<Dictionary<TenantFeature, bool>> GetAllFeaturesAsync(Guid tenantId)
    {
        var tenant = await _context.Tenants.FindAsync(tenantId);
        if (tenant == null)
        {
            return new Dictionary<TenantFeature, bool>();
        }

        return new Dictionary<TenantFeature, bool>
        {
            { TenantFeature.Analytics, tenant.EnableAnalytics },
            { TenantFeature.Reporting, tenant.EnableReporting },
            { TenantFeature.MobileApp, tenant.EnableMobileApp },
            { TenantFeature.ApiAccess, tenant.EnableApiAccess },
            { TenantFeature.CustomBranding, tenant.EnableCustomBranding },
            { TenantFeature.AdvancedWorkflows, tenant.EnableAdvancedWorkflows }
        };
    }

    public async Task<Dictionary<string, (int current, int max)>> GetUsageLimitsAsync(Guid tenantId)
    {
        var tenant = await _context.Tenants.FindAsync(tenantId);
        if (tenant == null)
        {
            return new Dictionary<string, (int, int)>();
        }

        return new Dictionary<string, (int, int)>
        {
            { "users", (tenant.CurrentUserCount, tenant.MaxUsers) },
            { "equipment", (tenant.CurrentEquipmentCount, tenant.MaxEquipment) },
            { "workorders", (tenant.CurrentWorkOrderCount, tenant.MaxWorkOrders) },
            { "storage_mb", ((int)tenant.CurrentStorageMB, (int)tenant.MaxStorageMB) }
        };
    }
}
