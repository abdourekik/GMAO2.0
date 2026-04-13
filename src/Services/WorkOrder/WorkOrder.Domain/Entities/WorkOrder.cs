using WorkOrder.Domain.Enums;

namespace WorkOrder.Domain.Entities;

public class WorkOrder : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // Equipment reference
    public Guid EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty; // Denormalized for easy display
    
    // Assignment
    public Guid? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
    public DateTime? AssignedAt { get; set; }
    
    // Status and Priority
    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;
    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
    public WorkOrderType Type { get; set; } = WorkOrderType.Corrective;
    
    // Scheduling
    public DateTime? ScheduledStartDate { get; set; }
    public DateTime? DueDate { get; set; }
    
    // Completion
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletionNotes { get; set; }
    
    // Time tracking
    public int? EstimatedHours { get; set; }
    public int? ActualHours { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
}