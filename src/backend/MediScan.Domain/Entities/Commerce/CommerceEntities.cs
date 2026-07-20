using MediScan.Domain.Common;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.Commerce;

public class SubscriptionPlan : BaseEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public SubscriptionPlanType PlanType { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "IRR";
    public int DurationDays { get; set; }
    public bool IncludesAiAnalysis { get; set; }
    public int MaxAnalysesPerMonth { get; set; }
    public int MaxAiRequestsPerMonth { get; set; }
    public string? FeaturesJson { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<UserSubscription> Subscriptions { get; set; } = new List<UserSubscription>();
}

public class UserSubscription : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.PendingPayment;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool AutoRenew { get; set; }
    public int AnalysesUsedThisPeriod { get; set; }
    public int AiRequestsUsedThisPeriod { get; set; }
    public DateTime? CancelledAt { get; set; }

    public User User { get; set; } = null!;
    public SubscriptionPlan Plan { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public class Payment : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid? SubscriptionId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "IRR";
    public string PaymentMethod { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public string? GatewayReference { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime? PaidAt { get; set; }
    public string? FailureReason { get; set; }
    public string? MetadataJson { get; set; }

    public User User { get; set; } = null!;
    public UserSubscription? Subscription { get; set; }
}
