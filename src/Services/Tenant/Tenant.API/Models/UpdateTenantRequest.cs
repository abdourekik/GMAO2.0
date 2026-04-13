namespace Tenant.API.Models;

public class UpdateTenantRequest
{
    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactPerson { get; set; }

    // Address fields
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }

    // Branding
    public string? LogoUrl { get; set; }
    public string? PrimaryColor { get; set; }
    public string? SecondaryColor { get; set; }

    // Settings
    public string? Timezone { get; set; }
    public string? DateFormat { get; set; }
    public string? TimeFormat { get; set; }
    public string? Currency { get; set; }
    public string? Language { get; set; }

    // Metadata
    public string? Notes { get; set; }
    public string? IndustryType { get; set; }
    public int? EmployeeCount { get; set; }
}
