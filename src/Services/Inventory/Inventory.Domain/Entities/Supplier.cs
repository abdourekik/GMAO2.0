namespace Inventory.Domain.Entities;

public class Supplier : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public int Rating { get; set; } // 1-5 stars

    // Navigation property
    [System.Text.Json.Serialization.JsonIgnore]
    public virtual ICollection<SparePart> SpareParts { get; set; } = new List<SparePart>();
}
