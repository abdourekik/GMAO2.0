using Planning.Domain.Enums;

namespace Planning.Domain.Entities;

/// <summary>
/// Represents a recurring maintenance schedule for equipment
/// </summary>
public class MaintenanceSchedule : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    // Equipment reference
    public Guid EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    
    // Schedule configuration
    public ScheduleType ScheduleType { get; set; }
    public RecurrencePattern RecurrencePattern { get; set; }
    public int RecurrenceInterval { get; set; } // Every X days/weeks/months
    public string? CronExpression { get; set; } // For complex schedules
    
    // Time-based
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    
    // Usage-based (optional)
    public int? UsageTriggerHours { get; set; } // Trigger after X operating hours
    public int? UsageTriggerCycles { get; set; } // Trigger after X cycles
    
    // Work order template
    public string WorkOrderTitle { get; set; } = string.Empty;
    public string WorkOrderDescription { get; set; } = string.Empty;
    public WorkOrderPriority DefaultPriority { get; set; }
    public WorkOrderType DefaultType { get; set; }
    public int EstimatedHours { get; set; }
    
    // Assignment
    public Guid? DefaultAssigneeId { get; set; }
    public string? DefaultAssigneeName { get; set; }
    
    // Status
    public bool IsActive { get; set; }
    public DateTime? LastExecutedAt { get; set; }
    public DateTime? NextExecutionAt { get; set; }
    
    // Execution tracking
    public int ExecutionCount { get; set; }
    
    // Navigation
    public ICollection<ScheduleExecution> Executions { get; set; } = new List<ScheduleExecution>();
}
