namespace Inventory.Domain.Events;

public class SparePartCreatedEvent
{
    public Guid SparePartId { get; set; }
    public string PartNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
    public Guid TenantId { get; set; }
    public DateTime CreatedAt { get; set; }
}
