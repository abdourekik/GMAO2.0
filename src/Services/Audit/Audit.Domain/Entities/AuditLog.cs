using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Audit.Domain.Enums;

namespace Audit.Domain.Entities;

/// <summary>
/// Audit log entry for all system activities
/// </summary>
public class AuditLog
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    // Tenant & User
    public Guid TenantId { get; set; }
    public Guid? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? UserName { get; set; }
    
    // Action Details
    public ActionType Action { get; set; }
    public EntityType EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public string? EntityName { get; set; }
    
    // Changes
    public string? OldValues { get; set; } // JSON
    public string? NewValues { get; set; } // JSON
    public Dictionary<string, string>? Changes { get; set; } // Field-level changes
    
    // Context
    public string? ServiceName { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? CorrelationId { get; set; }
    
    // Metadata
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public bool Success { get; set; } = true;
    public string? ErrorMessage { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
}
