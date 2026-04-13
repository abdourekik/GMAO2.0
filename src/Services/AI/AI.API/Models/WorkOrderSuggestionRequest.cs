namespace AI.API.Models;

public class WorkOrderSuggestionRequest
{
    public string EquipmentName { get; set; } = "";
    public string EquipmentType { get; set; } = "";
    public string Symptoms { get; set; } = "";
    public string? AdditionalContext { get; set; }
}
