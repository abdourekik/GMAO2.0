namespace Equipment.API.DTOs;

public class CreateEquipmentRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? SerialNumber { get; set; }
    public string? Model { get; set; }
    public string? Manufacturer { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public string Status { get; set; } = "Active";
    public string? Location { get; set; }
    public string? Category { get; set; }
    public string? Notes { get; set; }
}