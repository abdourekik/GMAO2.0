using Tenant.Domain.Enums;
using TenantEntity = Tenant.Domain.Entities.TenantEntity;

namespace Tenant.API.Models;

public class TenantResponse
{
    public Guid Id { get; set; }

    // Basic Info
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Domain { get; set; }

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
    public TenantStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public SubscriptionPlan SubscriptionPlan { get; set; }
    public string SubscriptionPlanName { get; set; } = string.Empty;
    public DateTime? SubscriptionStartDate { get; set; }
    public DateTime? SubscriptionEndDate { get; set; }

    // Limits
    public int MaxUsers { get; set; }
    public int MaxEquipment { get; set; }
    public int MaxWorkOrders { get; set; }
    public long MaxStorageMB { get; set; }

    // Usage
    public int CurrentUserCount { get; set; }
    public int CurrentEquipmentCount { get; set; }
    public int CurrentWorkOrderCount { get; set; }
    public long CurrentStorageMB { get; set; }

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

    // Feature Flags
    public bool EnableAnalytics { get; set; }
    public bool EnableReporting { get; set; }
    public bool EnableMobileApp { get; set; }
    public bool EnableApiAccess { get; set; }
    public bool EnableCustomBranding { get; set; }
    public bool EnableAdvancedWorkflows { get; set; }

    // Metadata
    public string? Notes { get; set; }
    public DateTime? LastActivityAt { get; set; }
    public string? IndustryType { get; set; }
    public int? EmployeeCount { get; set; }

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }

    public static TenantResponse FromEntity(TenantEntity e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        DisplayName = e.DisplayName,
        Description = e.Description,
        Domain = e.Domain,
        ContactEmail = e.ContactEmail,
        ContactPhone = e.ContactPhone,
        ContactPerson = e.ContactPerson,
        AddressLine1 = e.AddressLine1,
        AddressLine2 = e.AddressLine2,
        City = e.City,
        State = e.State,
        PostalCode = e.PostalCode,
        Country = e.Country,
        Status = e.Status,
        StatusName = e.Status.ToString(),
        SubscriptionPlan = e.SubscriptionPlan,
        SubscriptionPlanName = e.SubscriptionPlan.ToString(),
        SubscriptionStartDate = e.SubscriptionStartDate,
        SubscriptionEndDate = e.SubscriptionEndDate,
        MaxUsers = e.MaxUsers,
        MaxEquipment = e.MaxEquipment,
        MaxWorkOrders = e.MaxWorkOrders,
        MaxStorageMB = e.MaxStorageMB,
        CurrentUserCount = e.CurrentUserCount,
        CurrentEquipmentCount = e.CurrentEquipmentCount,
        CurrentWorkOrderCount = e.CurrentWorkOrderCount,
        CurrentStorageMB = e.CurrentStorageMB,
        LogoUrl = e.LogoUrl,
        PrimaryColor = e.PrimaryColor,
        SecondaryColor = e.SecondaryColor,
        Timezone = e.Timezone,
        DateFormat = e.DateFormat,
        TimeFormat = e.TimeFormat,
        Currency = e.Currency,
        Language = e.Language,
        EnableAnalytics = e.EnableAnalytics,
        EnableReporting = e.EnableReporting,
        EnableMobileApp = e.EnableMobileApp,
        EnableApiAccess = e.EnableApiAccess,
        EnableCustomBranding = e.EnableCustomBranding,
        EnableAdvancedWorkflows = e.EnableAdvancedWorkflows,
        Notes = e.Notes,
        LastActivityAt = e.LastActivityAt,
        IndustryType = e.IndustryType,
        EmployeeCount = e.EmployeeCount,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt,
        CreatedBy = e.CreatedBy
    };
}
