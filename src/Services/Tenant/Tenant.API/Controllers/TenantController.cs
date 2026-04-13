using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Tenant.API.Models;
using Tenant.Domain.Enums;
using Tenant.Domain.Events;
using Tenant.Infrastructure.Data;
using Tenant.Infrastructure.Messaging;
using Tenant.Infrastructure.Services;
using TenantEntity = Tenant.Domain.Entities.TenantEntity;

namespace Tenant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class TenantController : ControllerBase
{
    private readonly TenantDbContext _context;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ITenantFeatureService _featureService;
    private readonly ILogger<TenantController> _logger;

    public TenantController(
        TenantDbContext context,
        IMessagePublisher messagePublisher,
        ITenantFeatureService featureService,
        ILogger<TenantController> logger)
    {
        _context = context;
        _messagePublisher = messagePublisher;
        _featureService = featureService;
        _logger = logger;
    }

    // GET /api/tenant
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] TenantStatus? status,
        [FromQuery] SubscriptionPlan? subscriptionPlan,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {

        var query = _context.Tenants.AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (subscriptionPlan.HasValue)
            query = query.Where(t => t.SubscriptionPlan == subscriptionPlan.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t =>
                t.Name.Contains(search) ||
                t.DisplayName.Contains(search) ||
                t.ContactEmail.Contains(search));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => TenantResponse.FromEntity(t))
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    // GET /api/tenant/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {

        var tenants = await _context.Tenants.ToListAsync();

        var stats = new TenantStatsResponse
        {
            TotalTenants = tenants.Count,
            ActiveTenants = tenants.Count(t => t.Status == TenantStatus.Active),
            SuspendedTenants = tenants.Count(t => t.Status == TenantStatus.Suspended),
            InactiveTenants = tenants.Count(t => t.Status == TenantStatus.Inactive),
            TrialTenants = tenants.Count(t => t.Status == TenantStatus.Trial),
            ExpiredTenants = tenants.Count(t => t.Status == TenantStatus.Expired),
            PendingSetupTenants = tenants.Count(t => t.Status == TenantStatus.PendingSetup),
            FreePlanCount = tenants.Count(t => t.SubscriptionPlan == SubscriptionPlan.Free),
            StarterPlanCount = tenants.Count(t => t.SubscriptionPlan == SubscriptionPlan.Starter),
            ProfessionalPlanCount = tenants.Count(t => t.SubscriptionPlan == SubscriptionPlan.Professional),
            EnterprisePlanCount = tenants.Count(t => t.SubscriptionPlan == SubscriptionPlan.Enterprise),
            CustomPlanCount = tenants.Count(t => t.SubscriptionPlan == SubscriptionPlan.Custom),
            TotalActiveUsers = tenants.Sum(t => t.CurrentUserCount),
            TotalEquipment = tenants.Sum(t => t.CurrentEquipmentCount),
            TotalWorkOrders = tenants.Sum(t => t.CurrentWorkOrderCount)
        };

        return Ok(stats);
    }

    // GET /api/tenant/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {

        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant == null)
            return NotFound(new { message = $"Tenant {id} not found" });

        return Ok(TenantResponse.FromEntity(tenant));
    }

    // POST /api/tenant
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTenantRequest request)
    {

        var nameExists = await _context.Tenants.AnyAsync(t => t.Name == request.Name);
        if (nameExists)
            return Conflict(new { message = $"Tenant with name '{request.Name}' already exists" });

        var userId = GetUserId();
        var (maxUsers, maxEquipment, maxWorkOrders, maxStorage) = GetPlanLimits(request.SubscriptionPlan);

        var tenant = new TenantEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            DisplayName = request.DisplayName,
            ContactEmail = request.ContactEmail,
            ContactPhone = request.ContactPhone,
            Status = TenantStatus.PendingSetup,
            SubscriptionPlan = request.SubscriptionPlan,
            SubscriptionStartDate = DateTime.UtcNow,
            MaxUsers = maxUsers,
            MaxEquipment = maxEquipment,
            MaxWorkOrders = maxWorkOrders,
            MaxStorageMB = maxStorage,
            EnableAnalytics = request.SubscriptionPlan >= SubscriptionPlan.Starter,
            EnableReporting = request.SubscriptionPlan >= SubscriptionPlan.Starter,
            EnableMobileApp = request.SubscriptionPlan >= SubscriptionPlan.Professional,
            EnableApiAccess = request.SubscriptionPlan >= SubscriptionPlan.Professional,
            EnableCustomBranding = request.SubscriptionPlan >= SubscriptionPlan.Enterprise,
            EnableAdvancedWorkflows = request.SubscriptionPlan >= SubscriptionPlan.Enterprise,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("tenant.created", new TenantCreatedEvent
        {
            TenantId = tenant.Id,
            TenantName = tenant.Name,
            SubscriptionPlan = tenant.SubscriptionPlan.ToString(),
            ContactEmail = tenant.ContactEmail,
            CreatedAt = tenant.CreatedAt,
            CreatedBy = userId
        });

        _logger.LogInformation("Tenant {TenantId} ({Name}) created by {UserId}", tenant.Id, tenant.Name, userId);

        return CreatedAtAction(nameof(GetById), new { id = tenant.Id }, TenantResponse.FromEntity(tenant));
    }

    // PUT /api/tenant/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTenantRequest request)
    {

        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant == null)
            return NotFound(new { message = $"Tenant {id} not found" });

        var userId = GetUserId();
        var changedFields = new Dictionary<string, string>();

        if (request.DisplayName != null) { changedFields["DisplayName"] = request.DisplayName; tenant.DisplayName = request.DisplayName; }
        if (request.Description != null) { changedFields["Description"] = request.Description; tenant.Description = request.Description; }
        if (request.ContactEmail != null) { changedFields["ContactEmail"] = request.ContactEmail; tenant.ContactEmail = request.ContactEmail; }
        if (request.ContactPhone != null) { changedFields["ContactPhone"] = request.ContactPhone; tenant.ContactPhone = request.ContactPhone; }
        if (request.ContactPerson != null) { changedFields["ContactPerson"] = request.ContactPerson; tenant.ContactPerson = request.ContactPerson; }
        if (request.AddressLine1 != null) { tenant.AddressLine1 = request.AddressLine1; }
        if (request.AddressLine2 != null) { tenant.AddressLine2 = request.AddressLine2; }
        if (request.City != null) { tenant.City = request.City; }
        if (request.State != null) { tenant.State = request.State; }
        if (request.PostalCode != null) { tenant.PostalCode = request.PostalCode; }
        if (request.Country != null) { tenant.Country = request.Country; }
        if (request.LogoUrl != null) { tenant.LogoUrl = request.LogoUrl; }
        if (request.PrimaryColor != null) { tenant.PrimaryColor = request.PrimaryColor; }
        if (request.SecondaryColor != null) { tenant.SecondaryColor = request.SecondaryColor; }
        if (request.Timezone != null) { tenant.Timezone = request.Timezone; }
        if (request.DateFormat != null) { tenant.DateFormat = request.DateFormat; }
        if (request.TimeFormat != null) { tenant.TimeFormat = request.TimeFormat; }
        if (request.Currency != null) { tenant.Currency = request.Currency; }
        if (request.Language != null) { tenant.Language = request.Language; }
        if (request.Notes != null) { tenant.Notes = request.Notes; }
        if (request.IndustryType != null) { tenant.IndustryType = request.IndustryType; }
        if (request.EmployeeCount.HasValue) { tenant.EmployeeCount = request.EmployeeCount; }

        tenant.UpdatedAt = DateTime.UtcNow;
        tenant.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("tenant.updated", new TenantUpdatedEvent
        {
            TenantId = tenant.Id,
            TenantName = tenant.Name,
            UpdatedBy = userId,
            UpdatedAt = tenant.UpdatedAt!.Value,
            ChangedFields = changedFields
        });

        _logger.LogInformation("Tenant {TenantId} updated by {UserId}", id, userId);

        return Ok(TenantResponse.FromEntity(tenant));
    }

    // DELETE /api/tenant/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {

        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant == null)
            return NotFound(new { message = $"Tenant {id} not found" });

        var userId = GetUserId();
        tenant.IsDeleted = true;
        tenant.Status = TenantStatus.Inactive;
        tenant.UpdatedAt = DateTime.UtcNow;
        tenant.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("tenant.deleted", new TenantDeletedEvent
        {
            TenantId = tenant.Id,
            TenantName = tenant.Name,
            DeletedBy = userId,
            DeletedAt = DateTime.UtcNow
        });

        _logger.LogInformation("Tenant {TenantId} soft-deleted by {UserId}", id, userId);

        return NoContent();
    }

    // POST /api/tenant/{id}/activate
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
    {

        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant == null)
            return NotFound(new { message = $"Tenant {id} not found" });

        if (tenant.Status == TenantStatus.Active)
            return BadRequest(new { message = "Tenant is already active" });

        var oldStatus = tenant.Status.ToString();
        var userId = GetUserId();
        tenant.Status = TenantStatus.Active;
        tenant.UpdatedAt = DateTime.UtcNow;
        tenant.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("tenant.status_changed", new TenantStatusChangedEvent
        {
            TenantId = tenant.Id,
            TenantName = tenant.Name,
            OldStatus = oldStatus,
            NewStatus = TenantStatus.Active.ToString(),
            ChangedBy = userId,
            ChangedAt = DateTime.UtcNow
        });

        _logger.LogInformation("Tenant {TenantId} activated by {UserId}", id, userId);

        return Ok(new { message = "Tenant activated successfully", tenantId = id, status = "Active" });
    }

    // POST /api/tenant/{id}/suspend
    [HttpPost("{id:guid}/suspend")]
    public async Task<IActionResult> Suspend(Guid id, [FromBody] SuspendRequest? request = null)
    {

        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant == null)
            return NotFound(new { message = $"Tenant {id} not found" });

        if (tenant.Status == TenantStatus.Suspended)
            return BadRequest(new { message = "Tenant is already suspended" });

        var oldStatus = tenant.Status.ToString();
        var userId = GetUserId();
        tenant.Status = TenantStatus.Suspended;
        tenant.UpdatedAt = DateTime.UtcNow;
        tenant.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("tenant.status_changed", new TenantStatusChangedEvent
        {
            TenantId = tenant.Id,
            TenantName = tenant.Name,
            OldStatus = oldStatus,
            NewStatus = TenantStatus.Suspended.ToString(),
            Reason = request?.Reason,
            ChangedBy = userId,
            ChangedAt = DateTime.UtcNow
        });

        _logger.LogInformation("Tenant {TenantId} suspended by {UserId}", id, userId);

        return Ok(new { message = "Tenant suspended successfully", tenantId = id, status = "Suspended" });
    }

    // PUT /api/tenant/{id}/subscription
    [HttpPut("{id:guid}/subscription")]
    public async Task<IActionResult> UpdateSubscription(Guid id, [FromBody] UpdateSubscriptionRequest request)
    {

        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant == null)
            return NotFound(new { message = $"Tenant {id} not found" });

        var userId = GetUserId();
        var oldPlan = tenant.SubscriptionPlan.ToString();
        var (maxUsers, maxEquipment, maxWorkOrders, maxStorage) = GetPlanLimits(request.SubscriptionPlan);

        tenant.SubscriptionPlan = request.SubscriptionPlan;
        tenant.SubscriptionStartDate = request.EffectiveDate ?? DateTime.UtcNow;
        tenant.MaxUsers = maxUsers;
        tenant.MaxEquipment = maxEquipment;
        tenant.MaxWorkOrders = maxWorkOrders;
        tenant.MaxStorageMB = maxStorage;
        tenant.EnableAnalytics = request.SubscriptionPlan >= SubscriptionPlan.Starter;
        tenant.EnableReporting = request.SubscriptionPlan >= SubscriptionPlan.Starter;
        tenant.EnableMobileApp = request.SubscriptionPlan >= SubscriptionPlan.Professional;
        tenant.EnableApiAccess = request.SubscriptionPlan >= SubscriptionPlan.Professional;
        tenant.EnableCustomBranding = request.SubscriptionPlan >= SubscriptionPlan.Enterprise;
        tenant.EnableAdvancedWorkflows = request.SubscriptionPlan >= SubscriptionPlan.Enterprise;
        tenant.UpdatedAt = DateTime.UtcNow;
        tenant.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        _messagePublisher.PublishEvent("tenant.subscription_changed", new SubscriptionChangedEvent
        {
            TenantId = tenant.Id,
            TenantName = tenant.Name,
            OldPlan = oldPlan,
            NewPlan = request.SubscriptionPlan.ToString(),
            EffectiveDate = request.EffectiveDate ?? DateTime.UtcNow,
            ChangedBy = userId
        });

        _logger.LogInformation("Tenant {TenantId} subscription changed from {Old} to {New} by {UserId}",
            id, oldPlan, request.SubscriptionPlan, userId);

        return Ok(TenantResponse.FromEntity(tenant));
    }

    // GET /api/tenant/{id}/features
    [HttpGet("{id:guid}/features")]
    public async Task<IActionResult> GetFeatures(Guid id)
    {

        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant == null)
            return NotFound(new { message = $"Tenant {id} not found" });

        var features = await _featureService.GetAllFeaturesAsync(id);

        return Ok(new
        {
            tenantId = id,
            tenantName = tenant.Name,
            subscriptionPlan = tenant.SubscriptionPlan.ToString(),
            features = features.Select(f => new
            {
                feature = f.Key.ToString(),
                enabled = f.Value
            })
        });
    }

    // GET /api/tenant/{id}/usage
    [HttpGet("{id:guid}/usage")]
    public async Task<IActionResult> GetUsage(Guid id)
    {

        var tenant = await _context.Tenants.FindAsync(id);
        if (tenant == null)
            return NotFound(new { message = $"Tenant {id} not found" });

        var usage = await _featureService.GetUsageLimitsAsync(id);

        return Ok(new
        {
            tenantId = id,
            tenantName = tenant.Name,
            subscriptionPlan = tenant.SubscriptionPlan.ToString(),
            usage = usage.Select(u => new
            {
                resource = u.Key,
                current = u.Value.current,
                max = u.Value.max,
                percentUsed = u.Value.max > 0
                    ? Math.Round((double)u.Value.current / u.Value.max * 100, 1)
                    : 0,
                withinLimit = u.Value.current < u.Value.max
            })
        });
    }

    // GET /api/tenant/health
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health() =>
        Ok(new { status = "healthy", service = "TenantService", timestamp = DateTime.UtcNow });

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private bool IsAdminOrSuperAdmin()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        return role is "Admin" or "SuperAdmin";
    }

    private bool CanAccessTenant(Guid tenantId)
    {
        if (IsAdminOrSuperAdmin()) return true;
        return GetCallerTenantId() == tenantId;
    }

    private Guid GetCallerTenantId()
    {
        var claim = User.FindFirst("TenantId")?.Value;
        return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
    }

    private string GetUserId() =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";

    private static (int maxUsers, int maxEquipment, int maxWorkOrders, long maxStorage) GetPlanLimits(SubscriptionPlan plan) =>
        plan switch
        {
            SubscriptionPlan.Free => (5, 10, 50, 1024),
            SubscriptionPlan.Starter => (25, 100, 500, 5120),
            SubscriptionPlan.Professional => (100, 500, 5000, 20480),
            SubscriptionPlan.Enterprise => (1000, 5000, 100000, 102400),
            SubscriptionPlan.Custom => (int.MaxValue, int.MaxValue, int.MaxValue, long.MaxValue),
            _ => (5, 10, 50, 1024)
        };
}

public class SuspendRequest
{
    public string? Reason { get; set; }
}
