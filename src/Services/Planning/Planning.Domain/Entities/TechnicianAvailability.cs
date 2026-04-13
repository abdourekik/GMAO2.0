using Planning.Domain.Enums;

namespace Planning.Domain.Entities;

/// <summary>
/// Manages technician availability and shifts
/// </summary>
public class TechnicianAvailability : BaseEntity
{
    public Guid TechnicianId { get; set; }
    public string TechnicianName { get; set; } = string.Empty;
    
    // Availability period
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    // Daily schedule
    public TimeSpan? ShiftStartTime { get; set; }
    public TimeSpan? ShiftEndTime { get; set; }
    
    // Days of week (for recurring)
    public bool Monday { get; set; }
    public bool Tuesday { get; set; }
    public bool Wednesday { get; set; }
    public bool Thursday { get; set; }
    public bool Friday { get; set; }
    public bool Saturday { get; set; }
    public bool Sunday { get; set; }
    
    // Availability type
    public AvailabilityType AvailabilityType { get; set; }
    
    // Reason for unavailability
    public string? Reason { get; set; }
    
    // Capacity
    public int MaxConcurrentWorkOrders { get; set; } = 3;
}
