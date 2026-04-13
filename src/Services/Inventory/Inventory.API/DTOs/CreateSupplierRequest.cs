namespace Inventory.API.DTOs;

public class CreateSupplierRequest
{
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public int Rating { get; set; } = 3;
}
