using Tenant.Domain.Enums;

namespace Tenant.Infrastructure.Services;

public interface ITenantFeatureService
{
    Task<bool> HasFeatureAsync(Guid tenantId, TenantFeature feature);
    Task<bool> IsWithinLimitsAsync(Guid tenantId, string limitType, int currentValue);
    Task<Dictionary<TenantFeature, bool>> GetAllFeaturesAsync(Guid tenantId);
    Task<Dictionary<string, (int current, int max)>> GetUsageLimitsAsync(Guid tenantId);
}
