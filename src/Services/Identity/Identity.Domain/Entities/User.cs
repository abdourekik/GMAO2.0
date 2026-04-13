using Microsoft.AspNetCore.Identity;

namespace Identity.Domain.Entities;

public class User : IdentityUser<Guid>
{
    // Additional properties beyond IdentityUser
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Multi-tenant
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    
    // Full name property
    public string FullName => $"{FirstName} {LastName}";
}