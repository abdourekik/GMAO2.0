namespace Analytics.Domain.Entities;

/// <summary>
/// Stores calculated analytics snapshots for historical tracking
/// </summary>
public class DashboardSnapshot : BaseEntity
{
    public DateTime SnapshotDate { get; set; }
    
    // Equipment metrics
    public int TotalEquipment { get; set; }
    public int ActiveEquipment { get; set; }
    public int InactiveEquipment { get; set; }
    public int MaintenanceEquipment { get; set; }
    
    // Work Order metrics
    public int TotalWorkOrders { get; set; }
    public int OpenWorkOrders { get; set; }
    public int InProgressWorkOrders { get; set; }
    public int CompletedWorkOrders { get; set; }
    public int OverdueWorkOrders { get; set; }
    public decimal CompletionRate { get; set; }
    public double AverageCompletionTimeHours { get; set; }
    
    // Inventory metrics
    public int TotalSpareParts { get; set; }
    public int LowStockParts { get; set; }
    public int OutOfStockParts { get; set; }
    public decimal TotalInventoryValue { get; set; }
    
    // Maintenance KPIs
    public double MTBF { get; set; } // Mean Time Between Failures
    public double MTTR { get; set; } // Mean Time To Repair
    public decimal TotalMaintenanceCost { get; set; }
    public decimal PreventiveVsCorrectiveRatio { get; set; }
}
