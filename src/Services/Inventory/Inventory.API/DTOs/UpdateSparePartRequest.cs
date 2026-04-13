namespace Inventory.API.DTOs;

public class UpdateSparePartRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Manufacturer { get; set; }
    public decimal UnitPrice { get; set; }
    public int MinimumStockLevel { get; set; }
    public int ReorderLevel { get; set; }
    public string? Location { get; set; }
    public Guid? SupplierId { get; set; }
}
