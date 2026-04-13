using Planning.Domain.Enums;

namespace Planning.Domain.Entities;

/// <summary>
/// Tracks each execution of a maintenance schedule
/// </summary>
public class ScheduleExecution : BaseEntity
{
    public Guid ScheduleId { get; set; }
    public MaintenanceSchedule? Schedule { get; set; }
    
    public DateTime ScheduledFor { get; set; }
    public DateTime? ExecutedAt { get; set; }
    
    public ExecutionStatus Status { get; set; }
    
    // Generated work order reference
    public Guid? WorkOrderId { get; set; }
    public string? WorkOrderNumber { get; set; }
    
    // Execution details
    public string? ExecutionNotes { get; set; }
    public string? ErrorMessage { get; set; }
    
    // Skip reason
    public bool WasSkipped { get; set; }
    public string? SkipReason { get; set; }
}
