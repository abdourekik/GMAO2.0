namespace AI.API.Models;

public class EquipmentAnalysisRequest
{
    public string EquipmentName { get; set; } = "";
    public string EquipmentType { get; set; } = "";
    public int TotalWorkOrders { get; set; }
    public int FailuresLastMonth { get; set; }
    public string? MaintenanceHistory { get; set; }
}
