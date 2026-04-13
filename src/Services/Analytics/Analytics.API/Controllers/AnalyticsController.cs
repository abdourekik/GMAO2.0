using Analytics.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Analytics.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsCalculationService _analyticsService;
    private readonly ILogger<AnalyticsController> _logger;

    public AnalyticsController(
        IAnalyticsCalculationService analyticsService,
        ILogger<AnalyticsController> logger)
    {
        _analyticsService = analyticsService;
        _logger = logger;
    }

    private Guid GetTenantId()
    {
        var tenantIdClaim = User.FindFirst("TenantId")?.Value;
        return Guid.Parse(tenantIdClaim ?? throw new UnauthorizedAccessException("TenantId not found in token"));
    }

    /// <summary>
    /// Get complete dashboard overview with all analytics
    /// </summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(DashboardOverview), 200)]
    public async Task<IActionResult> GetDashboardOverview()
    {
        _logger.LogInformation("Getting dashboard overview");
        var tenantId = GetTenantId();
        var overview = await _analyticsService.GetDashboardOverviewAsync(tenantId);
        return Ok(overview);
    }

    /// <summary>
    /// Get equipment analytics
    /// </summary>
    [HttpGet("equipment")]
    [ProducesResponseType(typeof(EquipmentAnalytics), 200)]
    public async Task<IActionResult> GetEquipmentAnalytics()
    {
        _logger.LogInformation("Getting equipment analytics");
        var tenantId = GetTenantId();
        var analytics = await _analyticsService.GetEquipmentAnalyticsAsync(tenantId);
        return Ok(analytics);
    }

    /// <summary>
    /// Get work order analytics
    /// </summary>
    [HttpGet("workorders")]
    [ProducesResponseType(typeof(WorkOrderAnalytics), 200)]
    public async Task<IActionResult> GetWorkOrderAnalytics()
    {
        _logger.LogInformation("Getting work order analytics");
        var tenantId = GetTenantId();
        var analytics = await _analyticsService.GetWorkOrderAnalyticsAsync(tenantId);
        return Ok(analytics);
    }

    /// <summary>
    /// Get inventory analytics
    /// </summary>
    [HttpGet("inventory")]
    [ProducesResponseType(typeof(InventoryAnalytics), 200)]
    public async Task<IActionResult> GetInventoryAnalytics()
    {
        _logger.LogInformation("Getting inventory analytics");
        var tenantId = GetTenantId();
        var analytics = await _analyticsService.GetInventoryAnalyticsAsync(tenantId);
        return Ok(analytics);
    }

    /// <summary>
    /// Get maintenance KPIs
    /// </summary>
    [HttpGet("kpis")]
    [ProducesResponseType(typeof(MaintenanceKPIs), 200)]
    public async Task<IActionResult> GetMaintenanceKPIs()
    {
        _logger.LogInformation("Getting maintenance KPIs");
        var tenantId = GetTenantId();
        var kpis = await _analyticsService.GetMaintenanceKPIsAsync(tenantId);
        return Ok(kpis);
    }

    [HttpGet("trends")]
    public async Task<IActionResult> GetTrends()
    {
        _logger.LogInformation("Getting trends data");
        var tenantId = GetTenantId();
        var workOrderAnalytics = await _analyticsService.GetWorkOrderAnalyticsAsync(tenantId);
        var equipmentAnalytics = await _analyticsService.GetEquipmentAnalyticsAsync(tenantId);
        return Ok(new
        {
            workOrders = workOrderAnalytics.MonthlyTrend,
            equipmentMaintenance = equipmentAnalytics.MonthlyTrend
        });
    }
}
