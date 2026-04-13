using Audit.Domain.Entities;

namespace Audit.API.Models;

public class AuditLogResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? UserName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? EntityName { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public Dictionary<string, string>? Changes { get; set; }
    public string? ServiceName { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? CorrelationId { get; set; }
    public DateTime Timestamp { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }

    public static AuditLogResponse FromEntity(AuditLog e) => new()
    {
        Id = e.Id,
        TenantId = e.TenantId,
        UserId = e.UserId,
        UserEmail = e.UserEmail,
        UserName = e.UserName,
        Action = e.Action.ToString(),
        EntityType = e.EntityType.ToString(),
        EntityId = e.EntityId,
        EntityName = e.EntityName,
        OldValues = e.OldValues,
        NewValues = e.NewValues,
        Changes = e.Changes,
        ServiceName = e.ServiceName,
        IpAddress = e.IpAddress,
        UserAgent = e.UserAgent,
        CorrelationId = e.CorrelationId,
        Timestamp = e.Timestamp,
        Success = e.Success,
        ErrorMessage = e.ErrorMessage,
        Metadata = e.Metadata
    };
}
