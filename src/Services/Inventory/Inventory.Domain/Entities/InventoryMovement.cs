using Inventory.Domain.Enums;

namespace Inventory.Domain.Entities;

public class InventoryMovement : BaseEntity
{
    public Guid SparePartId { get; set; }
    public MovementType MovementType { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public ReferenceType ReferenceType { get; set; }
    public Guid? ReferenceId { get; set; }
    public string? Notes { get; set; }

    // Navigation property
    public virtual SparePart? SparePart { get; set; }
}
