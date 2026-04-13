using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Integration.API.Models;
using Integration.API.Services;
using Integration.Domain.Entities;
using Integration.Domain.Enums;
using Integration.Infrastructure.Data;
using Integration.Infrastructure.Services;

namespace Integration.API.Controllers;

[ApiController]
[Route("api/webhook")]
[Authorize(Roles = "Admin")]
public class WebhookController : ControllerBase
{
    private readonly IntegrationDbContext _context;
    private readonly IWebhookDeliveryService _deliveryService;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(
        IntegrationDbContext context,
        IWebhookDeliveryService deliveryService,
        ILogger<WebhookController> logger)
    {
        _context = context;
        _deliveryService = deliveryService;
        _logger = logger;
    }

    // GET /api/webhook
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? isActive,
        [FromQuery] WebhookStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = _context.Webhooks.AsQueryable();

        if (isActive.HasValue)
            query = query.Where(w => w.IsActive == isActive.Value);

        if (status.HasValue)
            query = query.Where(w => w.Status == status.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(w => w.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(w => WebhookResponse.FromEntity(w))
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    // GET /api/webhook/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var webhook = await _context.Webhooks.FindAsync(id);
        if (webhook == null)
            return NotFound(new { message = $"Webhook {id} not found" });

        return Ok(WebhookResponse.FromEntity(webhook));
    }

    // POST /api/webhook
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWebhookRequest request)
    {
        var webhook = new Webhook
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description ?? string.Empty,
            Url = request.Url,
            Secret = request.Secret ?? Guid.NewGuid().ToString("N"),
            Events = string.Join(",", request.Events),
            IsActive = true,
            Status = WebhookStatus.Active,
            MaxRetries = request.MaxRetries,
            RetryDelaySeconds = request.RetryDelaySeconds,
            CustomHeaders = request.CustomHeaders != null
                ? JsonSerializer.Serialize(request.CustomHeaders)
                : null,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = GetUserId()
        };

        _context.Webhooks.Add(webhook);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Webhook {Id} ({Name}) created", webhook.Id, webhook.Name);
        return CreatedAtAction(nameof(GetById), new { id = webhook.Id }, WebhookResponse.FromEntity(webhook));
    }

    // PUT /api/webhook/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWebhookRequest request)
    {
        var webhook = await _context.Webhooks.FindAsync(id);
        if (webhook == null)
            return NotFound(new { message = $"Webhook {id} not found" });

        if (request.Name != null) webhook.Name = request.Name;
        if (request.Description != null) webhook.Description = request.Description;
        if (request.Url != null) webhook.Url = request.Url;
        if (request.Secret != null) webhook.Secret = request.Secret;
        if (request.Events != null) webhook.Events = string.Join(",", request.Events);
        if (request.IsActive.HasValue)
        {
            webhook.IsActive = request.IsActive.Value;
            webhook.Status = request.IsActive.Value ? WebhookStatus.Active : WebhookStatus.Inactive;
        }
        if (request.MaxRetries.HasValue) webhook.MaxRetries = request.MaxRetries.Value;
        if (request.RetryDelaySeconds.HasValue) webhook.RetryDelaySeconds = request.RetryDelaySeconds.Value;
        if (request.CustomHeaders != null)
            webhook.CustomHeaders = JsonSerializer.Serialize(request.CustomHeaders);

        webhook.UpdatedAt = DateTime.UtcNow;
        webhook.UpdatedBy = GetUserId();

        await _context.SaveChangesAsync();

        _logger.LogInformation("Webhook {Id} updated", id);
        return Ok(WebhookResponse.FromEntity(webhook));
    }

    // DELETE /api/webhook/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var webhook = await _context.Webhooks.FindAsync(id);
        if (webhook == null)
            return NotFound(new { message = $"Webhook {id} not found" });

        webhook.IsDeleted = true;
        webhook.IsActive = false;
        webhook.Status = WebhookStatus.Inactive;
        webhook.UpdatedAt = DateTime.UtcNow;
        webhook.UpdatedBy = GetUserId();

        await _context.SaveChangesAsync();

        _logger.LogInformation("Webhook {Id} deleted", id);
        return NoContent();
    }

    // POST /api/webhook/{id}/test
    [HttpPost("{id:guid}/test")]
    public async Task<IActionResult> Test(Guid id)
    {
        var webhook = await _context.Webhooks.FindAsync(id);
        if (webhook == null)
            return NotFound(new { message = $"Webhook {id} not found" });

        var testPayload = JsonSerializer.Serialize(new
        {
            event_type = "webhook.test",
            timestamp = DateTime.UtcNow,
            webhook_id = id,
            message = "Test delivery from GMAO Integration Service"
        });

        try
        {
            await _deliveryService.DeliverWebhookAsync(id, "webhook.test", "webhook.test", testPayload);
            _logger.LogInformation("Test delivery initiated for webhook {Id}", id);
            return Ok(new { message = "Test delivery initiated", webhookId = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Test delivery failed for webhook {Id}", id);
            return Ok(new { message = "Test delivery attempted but failed", webhookId = id, error = ex.Message });
        }
    }

    // GET /api/webhook/{id}/deliveries
    [HttpGet("{id:guid}/deliveries")]
    public async Task<IActionResult> GetDeliveries(
        Guid id,
        [FromQuery] DeliveryStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var exists = await _context.Webhooks.AnyAsync(w => w.Id == id);
        if (!exists)
            return NotFound(new { message = $"Webhook {id} not found" });

        var query = _context.WebhookDeliveries.Where(d => d.WebhookId == id);

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new
            {
                d.Id,
                d.WebhookId,
                d.EventType,
                d.RoutingKey,
                Status = d.Status.ToString(),
                d.AttemptCount,
                d.DeliveredAt,
                d.NextRetryAt,
                d.ResponseStatusCode,
                d.ResponseTimeMs,
                d.ErrorMessage,
                d.CreatedAt
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    // GET /api/webhook/health
    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new { status = "healthy", service = "IntegrationService", timestamp = DateTime.UtcNow });

    private string GetUserId() =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "unknown";
}
