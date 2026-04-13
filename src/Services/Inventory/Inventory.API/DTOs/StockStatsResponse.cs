namespace Inventory.API.DTOs;

public class StockStatsResponse
{
    public int TotalParts { get; set; }
    public int LowStockParts { get; set; }
    public int OutOfStockParts { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int TotalMovementsToday { get; set; }
}
