using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Audit.API.Models;
using Audit.Domain.Enums;
using Audit.Infrastructure.Data;

namespace Audit.API.Controllers;

[ApiController]
[Route("api/security")]
[Authorize(Roles = "Admin,Manager")]
public class SecurityController : ControllerBase
{
    private readonly AuditDbContext _context;
    private readonly ILogger<SecurityController> _logger;

    public SecurityController(AuditDbContext context, ILogger<SecurityController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET /api/security/events
    [HttpGet("events")]
    public async Task<IActionResult> GetEvents(
        [FromQuery] Guid? tenantId,
        [FromQuery] string? eventType,
        [FromQuery] string? severity,
        [FromQuery] string? userId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool? success,
        [FromQuery] bool? requiresAction,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var filter = BuildSecurityFilter(tenantId, eventType, severity, userId, from, to, success, requiresAction);
            var total = await _context.SecurityEvents.CountDocumentsAsync(filter);
            var items = await _context.SecurityEvents
                .Find(filter)
                .SortByDescending(x => x.Timestamp)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();
            return Ok(new { total, page, pageSize, items = items.Select(SecurityEventResponse.FromEntity) });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MongoDB unavailable — returning empty security events");
            return Ok(new { total = 0, page, pageSize, items = Array.Empty<object>() });
        }
    }

    // GET /api/security/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(
        [FromQuery] Guid? tenantId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        try
        {
            var filter = BuildSecurityFilter(tenantId, null, null, null, from, to, null, null);
            var events = await _context.SecurityEvents.Find(filter).ToListAsync();
            var stats = new SecurityStatsResponse
            {
                TotalEvents = events.Count,
                ByEventType = events.GroupBy(e => e.EventType.ToString()).ToDictionary(g => g.Key, g => (long)g.Count()),
                BySeverity = events.GroupBy(e => e.Severity.ToString()).ToDictionary(g => g.Key, g => (long)g.Count()),
                CriticalCount = events.Count(e => e.Severity == Severity.Critical),
                RequiresActionCount = events.Count(e => e.RequiresAction)
            };
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MongoDB unavailable — returning empty security stats");
            return Ok(new SecurityStatsResponse
            {
                TotalEvents = 0,
                ByEventType = new Dictionary<string, long>(),
                BySeverity = new Dictionary<string, long>(),
                CriticalCount = 0,
                RequiresActionCount = 0
            });
        }
    }

    // GET /api/security/alerts
    [HttpGet("alerts")]
    public async Task<IActionResult> GetAlerts(
        [FromQuery] Guid? tenantId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var builder = Builders<Domain.Entities.SecurityEvent>.Filter;
            var filters = new List<FilterDefinition<Domain.Entities.SecurityEvent>>
            {
                builder.Or(
                    builder.Eq(x => x.Severity, Severity.Critical),
                    builder.Eq(x => x.Severity, Severity.Error),
                    builder.Eq(x => x.RequiresAction, true)
                )
            };
            if (tenantId.HasValue) filters.Add(builder.Eq(x => x.TenantId, tenantId.Value));
            if (from.HasValue) filters.Add(builder.Gte(x => x.Timestamp, from.Value));
            if (to.HasValue) filters.Add(builder.Lte(x => x.Timestamp, to.Value));

            var combinedFilter = builder.And(filters);
            var total = await _context.SecurityEvents.CountDocumentsAsync(combinedFilter);
            var items = await _context.SecurityEvents
                .Find(combinedFilter)
                .SortByDescending(x => x.Timestamp)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();
            return Ok(new { total, page, pageSize, items = items.Select(SecurityEventResponse.FromEntity) });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MongoDB unavailable — returning empty security alerts");
            return Ok(new { total = 0, page, pageSize, items = Array.Empty<object>() });
        }
    }

    // GET /api/security/health
    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new { status = "healthy", service = "AuditService-Security", timestamp = DateTime.UtcNow });

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static FilterDefinition<Domain.Entities.SecurityEvent> BuildSecurityFilter(
        Guid? tenantId,
        string? eventType,
        string? severity,
        string? userId,
        DateTime? from,
        DateTime? to,
        bool? success,
        bool? requiresAction)
    {
        var builder = Builders<Domain.Entities.SecurityEvent>.Filter;
        var filters = new List<FilterDefinition<Domain.Entities.SecurityEvent>>();

        if (tenantId.HasValue)
            filters.Add(builder.Eq(x => x.TenantId, tenantId.Value));

        if (!string.IsNullOrWhiteSpace(eventType) && Enum.TryParse<SecurityEventType>(eventType, true, out var et))
            filters.Add(builder.Eq(x => x.EventType, et));

        if (!string.IsNullOrWhiteSpace(severity) && Enum.TryParse<Severity>(severity, true, out var sev))
            filters.Add(builder.Eq(x => x.Severity, sev));

        if (!string.IsNullOrWhiteSpace(userId) && Guid.TryParse(userId, out var uid))
            filters.Add(builder.Eq(x => x.UserId, uid));

        if (success.HasValue)
            filters.Add(builder.Eq(x => x.Success, success.Value));

        if (requiresAction.HasValue)
            filters.Add(builder.Eq(x => x.RequiresAction, requiresAction.Value));

        if (from.HasValue)
            filters.Add(builder.Gte(x => x.Timestamp, from.Value));

        if (to.HasValue)
            filters.Add(builder.Lte(x => x.Timestamp, to.Value));

        return filters.Count > 0 ? builder.And(filters) : builder.Empty;
    }
}
