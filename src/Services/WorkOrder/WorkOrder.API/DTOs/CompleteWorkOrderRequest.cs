namespace WorkOrder.API.DTOs;

public class CompleteWorkOrderRequest
{
    public int? ActualHours { get; set; }
    public string? CompletionNotes { get; set; }
}