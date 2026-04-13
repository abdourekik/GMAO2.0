namespace WorkOrder.API.DTOs;

public class CreateWorkOrderRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical
    public string Type { get; set; } = "Corrective"; // Corrective, Preventive, Inspection, Emergency
    public DateTime? ScheduledStartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? EstimatedHours { get; set; }
    public string? Notes { get; set; }
}