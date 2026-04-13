using Planning.Domain.Enums;

namespace Planning.API.Models;

public class UpdateScheduleRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }

    // Schedule configuration
    public ScheduleType? ScheduleType { get; set; }
    public RecurrencePattern? RecurrencePattern { get; set; }
    public int? RecurrenceInterval { get; set; }
    public string? CronExpression { get; set; }

    // Time-based
    public DateTime? EndDate { get; set; }

    // Usage-based
    public int? UsageTriggerHours { get; set; }
    public int? UsageTriggerCycles { get; set; }

    // Work order template
    public string? WorkOrderTitle { get; set; }
    public string? WorkOrderDescription { get; set; }
    public WorkOrderPriority? DefaultPriority { get; set; }
    public WorkOrderType? DefaultType { get; set; }
    public int? EstimatedHours { get; set; }

    // Assignment
    public Guid? DefaultAssigneeId { get; set; }
    public string? DefaultAssigneeName { get; set; }
}
