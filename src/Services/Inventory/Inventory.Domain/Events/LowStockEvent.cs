namespace Inventory.Domain.Events;

public class LowStockEvent
{
    public Guid SparePartId { get; set; }
    public string PartNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int MinimumStockLevel { get; set; }
    public Guid TenantId { get; set; }
    public DateTime DetectedAt { get; set; }
}
