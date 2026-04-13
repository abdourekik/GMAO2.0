namespace Tenant.Domain.Entities;

/// <summary>
/// Key-value settings for a tenant (flexible configuration)
/// </summary>
public class TenantSettings : BaseEntity
{
    public Guid TenantId { get; set; }
    public TenantEntity Tenant { get; set; } = null!;
    
    public string Category { get; set; } = string.Empty; // e.g., "Email", "Notification", "Integration"
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public bool IsEncrypted { get; set; } // For sensitive values like API keys
    public bool IsPublic { get; set; } // Can be read by non-admin users
}
