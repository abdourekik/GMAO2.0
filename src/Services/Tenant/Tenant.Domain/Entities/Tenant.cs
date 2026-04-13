using Tenant.Domain.Enums;

namespace Tenant.Domain.Entities;

/// <summary>
/// Represents a tenant (organization) in the multi-tenant system
/// </summary>
public class TenantEntity : BaseEntity
{
    // Basic Info
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Domain { get; set; } // e.g., acme-corp.gmao.com
    
    // Contact Info
    public string ContactEmail { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public string? ContactPerson { get; set; }
    
    // Address
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    
    // Status & Subscription
    public TenantStatus Status { get; set; } = TenantStatus.Active;
    public SubscriptionPlan SubscriptionPlan { get; set; } = SubscriptionPlan.Free;
    public DateTime? SubscriptionStartDate { get; set; }
    public DateTime? SubscriptionEndDate { get; set; }
    
    // Limits (based on subscription)
    public int MaxUsers { get; set; } = 5;
    public int MaxEquipment { get; set; } = 10;
    public int MaxWorkOrders { get; set; } = 50;
    public long MaxStorageMB { get; set; } = 1024; // 1 GB
    
    // Usage Tracking
    public int CurrentUserCount { get; set; }
    public int CurrentEquipmentCount { get; set; }
    public int CurrentWorkOrderCount { get; set; }
    public long CurrentStorageMB { get; set; }
    
    // Branding
    public string? LogoUrl { get; set; }
    public string? PrimaryColor { get; set; } // Hex color
    public string? SecondaryColor { get; set; }
    
    // Settings
    public string? Timezone { get; set; } = "UTC";
    public string? DateFormat { get; set; } = "yyyy-MM-dd";
    public string? TimeFormat { get; set; } = "HH:mm";
    public string? Currency { get; set; } = "USD";
    public string? Language { get; set; } = "en";
    
    // Feature Flags
    public bool EnableAnalytics { get; set; } = true;
    public bool EnableReporting { get; set; } = true;
    public bool EnableMobileApp { get; set; } = false;
    public bool EnableApiAccess { get; set; } = false;
    public bool EnableCustomBranding { get; set; } = false;
    public bool EnableAdvancedWorkflows { get; set; } = false;
    
    // Metadata
    public string? Notes { get; set; }
    public DateTime? LastActivityAt { get; set; }
    public string? IndustryType { get; set; }
    public int? EmployeeCount { get; set; }
    
    // Navigation
    public ICollection<TenantSettings> Settings { get; set; } = new List<TenantSettings>();
}
