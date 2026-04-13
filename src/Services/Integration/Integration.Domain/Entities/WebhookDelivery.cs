using Integration.Domain.Enums;

namespace Integration.Domain.Entities;

/// <summary>
/// Tracks webhook delivery attempts and results
/// </summary>
public class WebhookDelivery : BaseEntity
{
    public Guid WebhookId { get; set; }
    public Webhook Webhook { get; set; } = null!;
    
    // Event Info
    public string EventType { get; set; } = string.Empty;
    public string RoutingKey { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty; // JSON
    
    // Delivery
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;
    public int AttemptCount { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? NextRetryAt { get; set; }
    
    // Response
    public int? ResponseStatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public string? ResponseHeaders { get; set; }
    public int ResponseTimeMs { get; set; }
    
    // Error
    public string? ErrorMessage { get; set; }
}
