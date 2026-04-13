using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Audit.Domain.Enums;

namespace Audit.Domain.Entities;

/// <summary>
/// Security-related events (login attempts, access denied, etc.)
/// </summary>
public class SecurityEvent
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid TenantId { get; set; }
    public SecurityEventType EventType { get; set; }
    public Severity Severity { get; set; }
    
    // User Info
    public Guid? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? Username { get; set; }
    
    // Event Details
    public string Description { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Reason { get; set; }
    
    // Context
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? Location { get; set; }
    public string? ServiceName { get; set; }
    
    // Metadata
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public Dictionary<string, string>? AdditionalData { get; set; }
    
    // Response
    public bool RequiresAction { get; set; }
    public bool NotificationSent { get; set; }
}
