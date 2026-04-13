namespace WorkOrder.API.DTOs;

public class AssignWorkOrderRequest
{
    public Guid AssignedToUserId { get; set; }
    public string AssignedToUserName { get; set; } = string.Empty;
}