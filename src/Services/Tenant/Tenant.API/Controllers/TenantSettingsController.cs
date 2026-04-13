using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Tenant.Domain.Entities;
using Tenant.Infrastructure.Data;

namespace Tenant.API.Controllers;

[ApiController]
[Route("api/tenant/{tenantId:guid}/settings")]
[Authorize(Roles = "Admin")]
public class TenantSettingsController : ControllerBase
{
    private readonly TenantDbContext _context;
    private readonly ILogger<TenantSettingsController> _logger;

    public TenantSettingsController(TenantDbContext context, ILogger<TenantSettingsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET /api/tenant/{tenantId}/settings
    [HttpGet]
    public async Task<IActionResult> GetAll(Guid tenantId, [FromQuery] string? category)
    {

        var tenantExists = await _context.Tenants.AnyAsync(t => t.Id == tenantId);
        if (!tenantExists)
            return NotFound(new { message = $"Tenant {tenantId} not found" });

        var query = _context.TenantSettings.Where(s => s.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(s => s.Category == category);

        var settings = await query
            .OrderBy(s => s.Category)
            .ThenBy(s => s.Key)
            .Select(s => new
            {
                s.Id,
                s.TenantId,
                s.Category,
                s.Key,
                Value = s.IsEncrypted ? "***" : s.Value,
                s.Description,
                s.IsEncrypted,
                s.IsPublic,
                s.CreatedAt,
                s.UpdatedAt
            })
            .ToListAsync();

        return Ok(settings);
    }

    // GET /api/tenant/{tenantId}/settings/{key}
    [HttpGet("{key}")]
    public async Task<IActionResult> GetByKey(Guid tenantId, string key)
    {

        var setting = await _context.TenantSettings
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Key == key);

        if (setting == null)
            return NotFound(new { message = $"Setting '{key}' not found for tenant {tenantId}" });

        return Ok(new
        {
            setting.Id,
            setting.TenantId,
            setting.Category,
            setting.Key,
            Value = setting.IsEncrypted ? "***" : setting.Value,
            setting.Description,
            setting.IsEncrypted,
            setting.IsPublic,
            setting.CreatedAt,
            setting.UpdatedAt
        });
    }

    // POST /api/tenant/{tenantId}/settings  (upsert)
    [HttpPost]
    public async Task<IActionResult> Upsert(Guid tenantId, [FromBody] UpsertSettingRequest request)
    {

        var tenantExists = await _context.Tenants.AnyAsync(t => t.Id == tenantId);
        if (!tenantExists)
            return NotFound(new { message = $"Tenant {tenantId} not found" });

        var userId = GetUserId();
        var existing = await _context.TenantSettings
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Key == request.Key);

        if (existing != null)
        {
            existing.Value = request.Value;
            existing.Category = request.Category ?? existing.Category;
            existing.Description = request.Description ?? existing.Description;
            existing.IsEncrypted = request.IsEncrypted;
            existing.IsPublic = request.IsPublic;
            existing.UpdatedAt = DateTime.UtcNow;
            existing.UpdatedBy = userId;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Setting '{Key}' updated for tenant {TenantId}", request.Key, tenantId);
            return Ok(new { message = "Setting updated", key = request.Key });
        }

        var setting = new TenantSettings
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Category = request.Category ?? "General",
            Key = request.Key,
            Value = request.Value,
            Description = request.Description,
            IsEncrypted = request.IsEncrypted,
            IsPublic = request.IsPublic,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.TenantSettings.Add(setting);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Setting '{Key}' created for tenant {TenantId}", request.Key, tenantId);
        return CreatedAtAction(nameof(GetByKey), new { tenantId, key = setting.Key },
            new { message = "Setting created", key = setting.Key });
    }

    // DELETE /api/tenant/{tenantId}/settings/{key}
    [HttpDelete("{key}")]
    public async Task<IActionResult> Delete(Guid tenantId, string key)
    {

        var setting = await _context.TenantSettings
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Key == key);

        if (setting == null)
            return NotFound(new { message = $"Setting '{key}' not found for tenant {tenantId}" });

        setting.IsDeleted = true;
        setting.UpdatedAt = DateTime.UtcNow;
        setting.UpdatedBy = GetUserId();
        await _context.SaveChangesAsync();

        _logger.LogInformation("Setting '{Key}' deleted for tenant {TenantId}", key, tenantId);
        return NoContent();
    }

    private bool CanAccessTenant(Guid tenantId)
    {
        // Super admins (no tenant claim or role=Admin) can access any tenant
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (role == "Admin" || role == "SuperAdmin") return true;

        var callerTenantId = GetCallerTenantId();
        return callerTenantId == tenantId;
    }

    private Guid GetCallerTenantId()
    {
        var claim = User.FindFirst("TenantId")?.Value;
        return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
    }

    private string GetUserId() =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";
}

public class UpsertSettingRequest
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Description { get; set; }
    public bool IsEncrypted { get; set; }
    public bool IsPublic { get; set; }
}
