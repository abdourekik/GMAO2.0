using Tenant.Domain.Enums;

namespace Tenant.API.Models;

public class UpdateSubscriptionRequest
{
    public SubscriptionPlan SubscriptionPlan { get; set; }
    public DateTime? EffectiveDate { get; set; }
}
