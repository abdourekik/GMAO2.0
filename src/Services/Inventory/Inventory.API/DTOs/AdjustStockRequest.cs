using Inventory.Domain.Enums;

namespace Inventory.API.DTOs;

public class AdjustStockRequest
{
    public int AdjustmentQuantity { get; set; } // Can be positive or negative
    public MovementType MovementType { get; set; }
    public ReferenceType ReferenceType { get; set; }
    public Guid? ReferenceId { get; set; }
    public string? Notes { get; set; }
}
