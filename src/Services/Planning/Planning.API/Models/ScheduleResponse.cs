using Planning.Domain.Entities;
using Planning.Domain.Enums;

namespace Planning.API.Models;

public class ScheduleResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Equipment reference
    public Guid EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;

    // Schedule configuration
    public ScheduleType ScheduleType { get; set; }
    public RecurrencePattern RecurrencePattern { get; set; }
    public int RecurrenceInterval { get; set; }
    public string? CronExpression { get; set; }

    // Time-based
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    // Usage-based
    public int? UsageTriggerHours { get; set; }
    public int? UsageTriggerCycles { get; set; }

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
    public int ExecutionCount { get; set; }

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }

    public static ScheduleResponse FromEntity(MaintenanceSchedule s) => new()
    {
        Id = s.Id,
        Title = s.Title,
        Description = s.Description,
        EquipmentId = s.EquipmentId,
        EquipmentName = s.EquipmentName,
        ScheduleType = s.ScheduleType,
        RecurrencePattern = s.RecurrencePattern,
        RecurrenceInterval = s.RecurrenceInterval,
        CronExpression = s.CronExpression,
        StartDate = s.StartDate,
        EndDate = s.EndDate,
        UsageTriggerHours = s.UsageTriggerHours,
        UsageTriggerCycles = s.UsageTriggerCycles,
        WorkOrderTitle = s.WorkOrderTitle,
        WorkOrderDescription = s.WorkOrderDescription,
        DefaultPriority = s.DefaultPriority,
        DefaultType = s.DefaultType,
        EstimatedHours = s.EstimatedHours,
        DefaultAssigneeId = s.DefaultAssigneeId,
        DefaultAssigneeName = s.DefaultAssigneeName,
        IsActive = s.IsActive,
        LastExecutedAt = s.LastExecutedAt,
        NextExecutionAt = s.NextExecutionAt,
        ExecutionCount = s.ExecutionCount,
        CreatedAt = s.CreatedAt,
        UpdatedAt = s.UpdatedAt,
        CreatedBy = s.CreatedBy
    };
}
