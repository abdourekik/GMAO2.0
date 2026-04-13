namespace Inventory.Domain.Events;

public class StockAdjustedEvent
{
    public Guid SparePartId { get; set; }
    public string PartNumber { get; set; } = string.Empty;
    public int OldQuantity { get; set; }
    public int NewQuantity { get; set; }
    public int AdjustmentAmount { get; set; }
    public Guid TenantId { get; set; }
    public DateTime AdjustedAt { get; set; }
}
