namespace WorkOrder.Domain.Events;

public class WorkOrderAssignedEvent
{
    public Guid WorkOrderId { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid AssignedToUserId { get; set; }
    public string AssignedToUserName { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public DateTime AssignedAt { get; set; }
}