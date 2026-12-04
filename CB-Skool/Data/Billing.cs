namespace CB_Skool.Data;

public enum PaymentStatus
{
    Pending = 1,
    Paid = 2,
    Failed = 3,
    Refunded = 4
}

public enum SubscriptionStatus
{
    Active = 1,
    Cancelled = 2,
    PastDue = 3
}

/// <summary>Created by the payment provider integration later (build step 8). Money is in piasters.</summary>
public class Payment
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public int GroupId { get; set; }
    public Group? Group { get; set; }

    /// <summary>Set when the payment buys one course (Buy now) instead of joining the group.</summary>
    public int? CourseId { get; set; }
    public string Provider { get; set; } = "";

    /// <summary>instapay, fawry, wallet or card.</summary>
    public string Method { get; set; } = "";
    public string? ProviderRef { get; set; }
    public long GrossMinor { get; set; }

    /// <summary>ClassBridge's 10%. Stored when the payment is made and never changed by a refund.</summary>
    public long FeeMinor { get; set; }
    public long ProviderChargeMinor { get; set; }
    public string Currency { get; set; } = "EGP";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PaidUtc { get; set; }
    public long RefundedMinor { get; set; }

    /// <summary>The student's answers to the join questions, copied to the membership when the payment succeeds.</summary>
    public string? JoinAnswersJson { get; set; }
}

public class Subscription
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public int GroupId { get; set; }
    public Group? Group { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    public DateTime? NextDueUtc { get; set; }
    public long PriceMinor { get; set; }
    public string Currency { get; set; } = "EGP";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public enum PayoutStatus
{
    Requested = 1,
    Paid = 2
}

/// <summary>A Teacher's request to be paid out (created from the earnings screen S6). Platform admins mark it paid in X4.</summary>
public class PayoutRequest
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public Group? Group { get; set; }
    public long AmountMinor { get; set; }
    public string Currency { get; set; } = "EGP";

    /// <summary>Bank or wallet details the Teacher entered.</summary>
    public string? AccountDetails { get; set; }
    public PayoutStatus Status { get; set; } = PayoutStatus.Requested;
    public DateTime RequestedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PaidUtc { get; set; }
    public string? Reference { get; set; }
}
