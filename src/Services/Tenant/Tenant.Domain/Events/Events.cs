namespace Tenant.Domain.Events;

public class TenantCreatedEvent
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string SubscriptionPlan { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}

public class TenantUpdatedEvent
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string UpdatedBy { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public Dictionary<string, string> ChangedFields { get; set; } = new();
}

public class TenantStatusChangedEvent
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}

public class SubscriptionChangedEvent
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string OldPlan { get; set; } = string.Empty;
    public string NewPlan { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
}

public class TenantDeletedEvent
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string DeletedBy { get; set; } = string.Empty;
    public DateTime DeletedAt { get; set; }
}
