using Integration.Domain.Entities;
using Integration.Domain.Enums;

namespace Integration.API.Models;

public class WebhookResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public List<string> Events { get; set; } = new();
    public bool IsActive { get; set; }
    public WebhookStatus Status { get; set; }
    public int MaxRetries { get; set; }
    public int RetryDelaySeconds { get; set; }
    public int TotalDeliveries { get; set; }
    public int SuccessfulDeliveries { get; set; }
    public int FailedDeliveries { get; set; }
    public DateTime? LastDeliveryAt { get; set; }
    public DateTime? LastSuccessAt { get; set; }
    public DateTime? LastFailureAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public static WebhookResponse FromEntity(Webhook w) => new()
    {
        Id = w.Id,
        TenantId = w.TenantId,
        Name = w.Name,
        Description = w.Description,
        Url = w.Url,
        Events = w.Events.Split(',', StringSplitOptions.RemoveEmptyEntries)
                         .Select(e => e.Trim())
                         .ToList(),
        IsActive = w.IsActive,
        Status = w.Status,
        MaxRetries = w.MaxRetries,
        RetryDelaySeconds = w.RetryDelaySeconds,
        TotalDeliveries = w.TotalDeliveries,
        SuccessfulDeliveries = w.SuccessfulDeliveries,
        FailedDeliveries = w.FailedDeliveries,
        LastDeliveryAt = w.LastDeliveryAt,
        LastSuccessAt = w.LastSuccessAt,
        LastFailureAt = w.LastFailureAt,
        CreatedAt = w.CreatedAt,
        UpdatedAt = w.UpdatedAt
    };
}
