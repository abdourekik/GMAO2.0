using Audit.Domain.Entities;

namespace Audit.API.Models;

public class SecurityEventResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? Username { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Reason { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? Location { get; set; }
    public string? ServiceName { get; set; }
    public DateTime Timestamp { get; set; }
    public Dictionary<string, string>? AdditionalData { get; set; }
    public bool RequiresAction { get; set; }
    public bool NotificationSent { get; set; }

    public static SecurityEventResponse FromEntity(SecurityEvent e) => new()
    {
        Id = e.Id,
        TenantId = e.TenantId,
        EventType = e.EventType.ToString(),
        Severity = e.Severity.ToString(),
        UserId = e.UserId,
        UserEmail = e.UserEmail,
        Username = e.Username,
        Description = e.Description,
        Success = e.Success,
        Reason = e.Reason,
        IpAddress = e.IpAddress,
        UserAgent = e.UserAgent,
        Location = e.Location,
        ServiceName = e.ServiceName,
        Timestamp = e.Timestamp,
        AdditionalData = e.AdditionalData,
        RequiresAction = e.RequiresAction,
        NotificationSent = e.NotificationSent
    };
}
