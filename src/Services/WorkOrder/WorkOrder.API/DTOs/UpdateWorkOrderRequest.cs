namespace WorkOrder.API.DTOs;

public class UpdateWorkOrderRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = "Medium";
    public string Type { get; set; } = "Corrective";
    public DateTime? ScheduledStartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? EstimatedHours { get; set; }
    public string? Notes { get; set; }
}