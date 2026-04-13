namespace Analytics.Domain.Events;

public class AnalyticsSnapshotCreatedEvent
{
    public Guid SnapshotId { get; set; }
    public DateTime SnapshotDate { get; set; }
    public Guid TenantId { get; set; }
    public DateTime CreatedAt { get; set; }
}
