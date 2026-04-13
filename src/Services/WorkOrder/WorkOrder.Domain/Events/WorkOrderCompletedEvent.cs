namespace WorkOrder.Domain.Events;

public class WorkOrderCompletedEvent
{
    public Guid WorkOrderId { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid EquipmentId { get; set; }
    public Guid TenantId { get; set; }
    public DateTime CompletedAt { get; set; }
    public int? ActualHours { get; set; }
    public string? CompletionNotes { get; set; }
}