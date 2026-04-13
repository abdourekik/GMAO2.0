using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Audit.API.Models;
using Audit.Domain.Entities;
using Audit.Domain.Enums;
using Audit.Infrastructure.Data;

namespace Audit.API.Controllers;

[ApiController]
[Route("api/audit")]
[Authorize(Roles = "Admin,Manager")]
public class AuditController : ControllerBase
{
    private readonly AuditDbContext _context;
    private readonly ILogger<AuditController> _logger;

    public AuditController(AuditDbContext context, ILogger<AuditController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET /api/audit
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? userId,
        [FromQuery] string? entityType,
        [FromQuery] string? action,
        [FromQuery] string? serviceName,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool? success,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var filter = BuildAuditFilter(userId, entityType, action, serviceName, from, to, success);
            var total = await _context.AuditLogs.CountDocumentsAsync(filter);
            var items = await _context.AuditLogs
                .Find(filter)
                .SortByDescending(x => x.Timestamp)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();
            return Ok(new { total, page, pageSize, items = items.Select(AuditLogResponse.FromEntity) });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MongoDB unavailable — returning empty audit logs");
            return Ok(new { total = 0, page, pageSize, items = Array.Empty<object>() });
        }
    }

    // GET /api/audit/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        try
        {
            var filter = BuildAuditFilter(null, null, null, null, from, to, null);
            var logs = await _context.AuditLogs.Find(filter).ToListAsync();
            var stats = new AuditStatsResponse
            {
                TotalLogs = logs.Count,
                ByAction = logs.GroupBy(l => l.Action.ToString()).ToDictionary(g => g.Key, g => (long)g.Count()),
                ByEntityType = logs.GroupBy(l => l.EntityType.ToString()).ToDictionary(g => g.Key, g => (long)g.Count()),
                ByUser = logs
                    .Where(l => l.UserEmail != null)
                    .GroupBy(l => l.UserEmail!)
                    .OrderByDescending(g => g.Count())
                    .Take(20)
                    .ToDictionary(g => g.Key, g => (long)g.Count()),
                OldestEntry = logs.Count > 0 ? logs.Min(l => l.Timestamp) : null,
                NewestEntry = logs.Count > 0 ? logs.Max(l => l.Timestamp) : null
            };
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MongoDB unavailable — returning empty audit stats");
            return Ok(new AuditStatsResponse
            {
                TotalLogs = 0,
                ByAction = new Dictionary<string, long>(),
                ByEntityType = new Dictionary<string, long>(),
                ByUser = new Dictionary<string, long>()
            });
        }
    }

    // GET /api/audit/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var log = await _context.AuditLogs.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (log == null)
                return NotFound(new { message = $"Audit log {id} not found" });
            return Ok(AuditLogResponse.FromEntity(log));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MongoDB unavailable");
            return NotFound(new { message = $"Audit log {id} not found" });
        }
    }

    // GET /api/audit/search
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? query,
        [FromQuery] Guid? userId,
        [FromQuery] string? entityType,
        [FromQuery] string? action,
        [FromQuery] string? serviceName,
        [FromQuery] string? correlationId,
        [FromQuery] Guid? entityId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool? success,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var filterList = new List<FilterDefinition<AuditLog>>();
            var builder = Builders<AuditLog>.Filter;

            if (userId.HasValue)
                filterList.Add(builder.Eq(x => x.UserId, userId.Value));
            if (!string.IsNullOrWhiteSpace(entityType) && Enum.TryParse<EntityType>(entityType, true, out var et))
                filterList.Add(builder.Eq(x => x.EntityType, et));
            if (!string.IsNullOrWhiteSpace(action) && Enum.TryParse<ActionType>(action, true, out var at))
                filterList.Add(builder.Eq(x => x.Action, at));
            if (!string.IsNullOrWhiteSpace(serviceName))
                filterList.Add(builder.Eq(x => x.ServiceName, serviceName));
            if (!string.IsNullOrWhiteSpace(correlationId))
                filterList.Add(builder.Eq(x => x.CorrelationId, correlationId));
            if (entityId.HasValue)
                filterList.Add(builder.Eq(x => x.EntityId, entityId.Value));
            if (success.HasValue)
                filterList.Add(builder.Eq(x => x.Success, success.Value));
            if (from.HasValue)
                filterList.Add(builder.Gte(x => x.Timestamp, from.Value));
            if (to.HasValue)
                filterList.Add(builder.Lte(x => x.Timestamp, to.Value));
            if (!string.IsNullOrWhiteSpace(query))
            {
                filterList.Add(builder.Or(
                    builder.Regex(x => x.UserEmail, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                    builder.Regex(x => x.EntityName, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                    builder.Regex(x => x.ServiceName, new MongoDB.Bson.BsonRegularExpression(query, "i"))
                ));
            }

            var combinedFilter = filterList.Count > 0 ? builder.And(filterList) : builder.Empty;
            var total = await _context.AuditLogs.CountDocumentsAsync(combinedFilter);
            var items = await _context.AuditLogs
                .Find(combinedFilter)
                .SortByDescending(x => x.Timestamp)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();
            return Ok(new { total, page, pageSize, items = items.Select(AuditLogResponse.FromEntity) });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MongoDB unavailable — returning empty search results");
            return Ok(new { total = 0, page, pageSize, items = Array.Empty<object>() });
        }
    }

    // GET /api/audit/export
    [HttpGet("export")]
    public async Task<IActionResult> Export(
        [FromQuery] Guid? userId,
        [FromQuery] string? entityType,
        [FromQuery] string? action,
        [FromQuery] string? serviceName,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool? success)
    {
        try
        {
            var filter = BuildAuditFilter(userId, entityType, action, serviceName, from, to, success);
            var logs = await _context.AuditLogs
                .Find(filter)
                .SortByDescending(x => x.Timestamp)
                .Limit(10000)
                .ToListAsync();
            var csv = BuildCsv(logs);
            var fileName = $"audit-export-{DateTime.UtcNow:yyyyMMdd-HHmmss}.csv";
            _logger.LogInformation("Exported {Count} audit logs to CSV", logs.Count);
            return File(Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MongoDB unavailable — export failed");
            var emptyCsv = BuildCsv([]);
            return File(Encoding.UTF8.GetBytes(emptyCsv), "text/csv", "audit-export-empty.csv");
        }
    }

    // GET /api/audit/health
    [AllowAnonymous]
    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new { status = "healthy", service = "AuditService", timestamp = DateTime.UtcNow });

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static FilterDefinition<AuditLog> BuildAuditFilter(
        Guid? userId,
        string? entityType,
        string? action,
        string? serviceName,
        DateTime? from,
        DateTime? to,
        bool? success)
    {
        var builder = Builders<AuditLog>.Filter;
        var filters = new List<FilterDefinition<AuditLog>>();

        if (userId.HasValue)
            filters.Add(builder.Eq(x => x.UserId, userId.Value));

        if (!string.IsNullOrWhiteSpace(entityType) && Enum.TryParse<EntityType>(entityType, true, out var et))
            filters.Add(builder.Eq(x => x.EntityType, et));

        if (!string.IsNullOrWhiteSpace(action) && Enum.TryParse<ActionType>(action, true, out var at))
            filters.Add(builder.Eq(x => x.Action, at));

        if (!string.IsNullOrWhiteSpace(serviceName))
            filters.Add(builder.Eq(x => x.ServiceName, serviceName));

        if (success.HasValue)
            filters.Add(builder.Eq(x => x.Success, success.Value));

        if (from.HasValue)
            filters.Add(builder.Gte(x => x.Timestamp, from.Value));

        if (to.HasValue)
            filters.Add(builder.Lte(x => x.Timestamp, to.Value));

        return filters.Count > 0 ? builder.And(filters) : builder.Empty;
    }

    private static string BuildCsv(List<AuditLog> logs)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,Timestamp,TenantId,UserId,UserEmail,Action,EntityType,EntityId,EntityName,ServiceName,IpAddress,Success,ErrorMessage");

        foreach (var log in logs)
        {
            sb.AppendLine(string.Join(",",
                log.Id,
                log.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                log.TenantId,
                log.UserId,
                EscapeCsv(log.UserEmail),
                log.Action,
                log.EntityType,
                log.EntityId,
                EscapeCsv(log.EntityName),
                EscapeCsv(log.ServiceName),
                EscapeCsv(log.IpAddress),
                log.Success,
                EscapeCsv(log.ErrorMessage)
            ));
        }

        return sb.ToString();
    }

    private static string EscapeCsv(string? value)
    {
        if (value == null) return string.Empty;
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
