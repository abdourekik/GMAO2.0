using Planning.Domain.Enums;

namespace Planning.API.Models;

public class CreateScheduleRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Equipment reference
    public Guid EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;

    // Schedule configuration
    public ScheduleType ScheduleType { get; set; }
    public RecurrencePattern RecurrencePattern { get; set; }
    public int RecurrenceInterval { get; set; } = 1;
    public string? CronExpression { get; set; }

    // Time-based
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    // Usage-based (optional)
    public int? UsageTriggerHours { get; set; }
    public int? UsageTriggerCycles { get; set; }

    // Work order template
    public string WorkOrderTitle { get; set; } = string.Empty;
    public string? WorkOrderDescription { get; set; }
    public WorkOrderPriority DefaultPriority { get; set; } = WorkOrderPriority.Medium;
    public WorkOrderType DefaultType { get; set; } = WorkOrderType.Preventive;
    public int EstimatedHours { get; set; } = 1;

    // Assignment
    public Guid? DefaultAssigneeId { get; set; }
    public string? DefaultAssigneeName { get; set; }
}
