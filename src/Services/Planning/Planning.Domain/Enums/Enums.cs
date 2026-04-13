namespace Planning.Domain.Enums;

public enum ScheduleType
{
    TimeBased = 0,      // Based on calendar time
    UsageBased = 1,     // Based on equipment usage (hours/cycles)
    ConditionBased = 2, // Based on equipment condition
    Hybrid = 3          // Combination of time and usage
}

public enum RecurrencePattern
{
    Daily = 0,
    Weekly = 1,
    Monthly = 2,
    Quarterly = 3,
    Yearly = 4,
    Custom = 5  // Uses cron expression
}

public enum WorkOrderPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public enum WorkOrderType
{
    Corrective = 0,
    Preventive = 1,
    Inspection = 2,
    Emergency = 3
}

public enum ExecutionStatus
{
    Pending = 0,
    Executing = 1,
    Completed = 2,
    Failed = 3,
    Skipped = 4,
    Cancelled = 5
}

public enum AvailabilityType
{
    Available = 0,
    Unavailable = 1,
    Vacation = 2,
    SickLeave = 3,
    Training = 4,
    OnCall = 5
}
