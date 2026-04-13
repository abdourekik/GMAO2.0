namespace Inventory.Domain.Entities;

public class SparePart : BaseEntity
{
    public string PartNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Manufacturer { get; set; }
    public decimal UnitPrice { get; set; }
    public int QuantityInStock { get; set; }
    public int MinimumStockLevel { get; set; }
    public int ReorderLevel { get; set; }
    public string? Location { get; set; }
    public Guid? SupplierId { get; set; }

    // Navigation property
    public virtual Supplier? Supplier { get; set; }
    public virtual ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();
}
