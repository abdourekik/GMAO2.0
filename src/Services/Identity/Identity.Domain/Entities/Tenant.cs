namespace Identity.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string? Domain { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Subscription
    public string SubscriptionPlan { get; set; } = "Trial"; // Trial, Basic, Pro, Enterprise
    public DateTime SubscriptionStartDate { get; set; }
    public DateTime SubscriptionEndDate { get; set; }
    
    // Limits
    public int MaxUsers { get; set; } = 5;
    public int MaxEquipment { get; set; } = 50;
    
    // Navigation
    public ICollection<User> Users { get; set; } = new List<User>();
}