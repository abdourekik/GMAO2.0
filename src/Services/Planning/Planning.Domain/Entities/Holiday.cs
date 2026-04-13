namespace Planning.Domain.Entities;

/// <summary>
/// Company holidays when maintenance should not be scheduled
/// </summary>
public class Holiday : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public DateTime Date { get; set; }
    
    // For recurring holidays
    public bool IsRecurring { get; set; }
    public int? RecurringMonth { get; set; } // 1-12
    public int? RecurringDay { get; set; } // 1-31
    
    // Impact on scheduling
    public bool BlockScheduling { get; set; } = true;
    public bool BlockWorkOrderExecution { get; set; } = true;
}
