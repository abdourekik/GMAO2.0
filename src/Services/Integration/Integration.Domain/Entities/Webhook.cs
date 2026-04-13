using Integration.Domain.Enums;

namespace Integration.Domain.Entities;

/// <summary>
/// Webhook subscription for sending events to external systems
/// </summary>
public class Webhook : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty; // For HMAC signature
    
    // Events to subscribe to
    public string Events { get; set; } = string.Empty; // Comma-separated routing keys
    
    // Status
    public bool IsActive { get; set; } = true;
    public WebhookStatus Status { get; set; } = WebhookStatus.Active;
    
    // Retry configuration
    public int MaxRetries { get; set; } = 3;
    public int RetryDelaySeconds { get; set; } = 60;
    
    // Statistics
    public int TotalDeliveries { get; set; }
    public int SuccessfulDeliveries { get; set; }
    public int FailedDeliveries { get; set; }
    public DateTime? LastDeliveryAt { get; set; }
    public DateTime? LastSuccessAt { get; set; }
    public DateTime? LastFailureAt { get; set; }
    
    // Headers
    public string? CustomHeaders { get; set; } // JSON
    
    // Navigation
    public ICollection<WebhookDelivery> Deliveries { get; set; } = new List<WebhookDelivery>();
}
