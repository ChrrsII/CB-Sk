using System.Text.Json;
using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

public record JoinOffer(Group Group, List<JoinQuestion> Questions, GroupMemberStatus? MemberStatus);

public enum JoinOutcome
{
    Joined,
    Requested
}

public static class Money
{
    public static string Format(long minor, string currency) =>
        (minor / 100m).ToString("N2", System.Globalization.CultureInfo.InvariantCulture) + " " + currency;

    /// <summary>ClassBridge's 10%, rounded to the nearest piaster. Stored on the payment and never changed by a refund.</summary>
    public static long Fee(long grossMinor) =>
        (long)Math.Round(grossMinor * 0.10m, MidpointRounding.AwayFromZero);
}

public class JoinService(AppDbContext db, NotificationService notifications)
{
    public async Task<JoinOffer?> GetOfferAsync(string slug, string userId)
    {
        var group = await db.Groups.Include(g => g.JoinQuestions).FirstOrDefaultAsync(g => g.Slug == slug);
        if (group is null) return null;

        var status = await db.GroupMembers
            .Where(m => m.GroupId == group.Id && m.UserId == userId)
            .Select(m => (GroupMemberStatus?)m.Status).FirstOrDefaultAsync();
        return new JoinOffer(group, group.JoinQuestions.OrderBy(q => q.SortOrder).ToList(), status);
    }

    /// <summary>Every question must be answered. Returns the answers as JSON, or null when one is missing.</summary>
    public static string? AnswersJson(List<JoinQuestion> questions, Func<int, string?> answerFor)
    {
        var answers = new Dictionary<string, string>();
        foreach (var q in questions)
        {
            var a = answerFor(q.Id)?.Trim();
            if (string.IsNullOrEmpty(a)) return null;
            answers[q.Text] = a.Length > 500 ? a[..500] : a;
        }
        return JsonSerializer.Serialize(answers);
    }

    /// <summary>Free group: join at once, or send a request when the group approves new members.</summary>
    public async Task<JoinOutcome> JoinFreeAsync(Group group, AppUser student, string? answersJson)
    {
        var status = group.RequiresApproval ? GroupMemberStatus.Pending : GroupMemberStatus.Active;
        await SetMembershipAsync(group.Id, student.Id, status, answersJson);

        await notifications.AddAsync(group.OwnerId,
            group.RequiresApproval ? NotificationTypes.JoinRequest : NotificationTypes.NewMember,
            name: student.DisplayName, groupId: group.Id, url: "/groups");

        return group.RequiresApproval ? JoinOutcome.Requested : JoinOutcome.Joined;
    }

    /// <summary>Creates or updates the membership row. A removed or pending member reuses the same row.</summary>
    public async Task SetMembershipAsync(int groupId, string userId, GroupMemberStatus status, string? answersJson)
    {
        var member = await db.GroupMembers.FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == userId);
        if (member is null)
        {
            member = new GroupMember { GroupId = groupId, UserId = userId, Role = GroupRole.Student };
            db.GroupMembers.Add(member);
        }
        member.Status = status;
        member.JoinedUtc = DateTime.UtcNow;
        if (answersJson is not null) member.AnswersJson = answersJson;
        await db.SaveChangesAsync();
    }
}

public class PaymentService(AppDbContext db, PaymentProviderRegistry providers, JoinService join, NotificationService notifications)
{
    /// <summary>Creates a pending payment for joining a paid group. Returns null when no provider supports the method.</summary>
    public async Task<Payment?> CreatePendingAsync(AppUser student, Group group, string method, string? answersJson)
    {
        var provider = providers.Find(method);
        if (provider is null) return null;

        var payment = new Payment
        {
            StudentId = student.Id,
            GroupId = group.Id,
            Provider = provider.Id,
            Method = method,
            GrossMinor = group.PriceMinor,
            FeeMinor = Money.Fee(group.PriceMinor),
            Currency = group.Currency,
            Status = PaymentStatus.Pending,
            JoinAnswersJson = answersJson
        };
        db.Payments.Add(payment);
        await db.SaveChangesAsync();
        return payment;
    }

    /// <summary>Creates a pending payment for a Buy now course. The student must already be a member of the group.</summary>
    public async Task<Payment?> CreateCoursePendingAsync(AppUser student, Course course, Group group, string method)
    {
        var provider = providers.Find(method);
        if (provider is null || course.Access != CourseAccess.BuyNow || course.PriceMinor <= 0) return null;

        var payment = new Payment
        {
            StudentId = student.Id,
            GroupId = group.Id,
            CourseId = course.Id,
            Provider = provider.Id,
            Method = method,
            GrossMinor = course.PriceMinor,
            FeeMinor = Money.Fee(course.PriceMinor),
            Currency = group.Currency,
            Status = PaymentStatus.Pending
        };
        db.Payments.Add(payment);
        await db.SaveChangesAsync();
        return payment;
    }

    public Task<string> StartCheckoutAsync(Payment payment, string returnUrl) =>
        providers.Find(payment.Method)!.StartCheckoutAsync(payment, returnUrl);

    /// <summary>Called by the provider's webhook (or the sandbox page): the student becomes an active member.</summary>
    public async Task MarkPaidAsync(int paymentId, string? providerRef = null)
    {
        var payment = await db.Payments.Include(p => p.Group).FirstOrDefaultAsync(p => p.Id == paymentId);
        if (payment is null || payment.Status == PaymentStatus.Paid) return;

        payment.Status = PaymentStatus.Paid;
        payment.PaidUtc = DateTime.UtcNow;
        if (providerRef is not null) payment.ProviderRef = providerRef;
        var group = payment.Group!;

        if (payment.CourseId is not null)
        {
            // A course purchase: the student keeps their group role and gets the course.
            if (!await db.CoursePurchases.AnyAsync(c => c.CourseId == payment.CourseId && c.StudentId == payment.StudentId))
                db.CoursePurchases.Add(new CoursePurchase { CourseId = payment.CourseId.Value, StudentId = payment.StudentId, PaymentId = payment.Id });
            await db.SaveChangesAsync();

            var buyer = await db.Users.Where(u => u.Id == payment.StudentId).Select(u => u.DisplayName).FirstAsync();
            await notifications.AddAsync(payment.StudentId, NotificationTypes.PaymentReceived, name: group.Name, groupId: group.Id, url: "/settings/payments");
            await notifications.AddForParentsAsync(payment.StudentId, NotificationTypes.PaymentReceived, group.Name, $"/parent/child/{payment.StudentId}/payments");
            await notifications.AddAsync(group.OwnerId, NotificationTypes.PaymentReceived, name: buyer, groupId: group.Id, url: "/groups");
            return;
        }

        if (group.PriceType == GroupPriceType.Subscription)
        {
            db.Subscriptions.Add(new Subscription
            {
                StudentId = payment.StudentId,
                GroupId = group.Id,
                PriceMinor = group.PriceMinor,
                Currency = group.Currency,
                Status = SubscriptionStatus.Active,
                NextDueUtc = group.BillingPeriod == BillingPeriod.Annual
                    ? DateTime.UtcNow.AddYears(1)
                    : DateTime.UtcNow.AddMonths(1)
            });
        }
        await db.SaveChangesAsync();

        await join.SetMembershipAsync(group.Id, payment.StudentId, GroupMemberStatus.Active, payment.JoinAnswersJson);

        var student = await db.Users.Where(u => u.Id == payment.StudentId).Select(u => u.DisplayName).FirstAsync();
        await notifications.AddAsync(payment.StudentId, NotificationTypes.PaymentReceived, name: group.Name, groupId: group.Id, url: "/settings/payments");
        await notifications.AddForParentsAsync(payment.StudentId, NotificationTypes.PaymentReceived, group.Name, $"/parent/child/{payment.StudentId}/payments");
        await notifications.AddAsync(group.OwnerId, NotificationTypes.PaymentReceived, name: student, groupId: group.Id, url: "/groups");
        await notifications.AddAsync(group.OwnerId, NotificationTypes.NewMember, name: student, groupId: group.Id, url: "/groups");
    }

    public async Task MarkFailedAsync(int paymentId)
    {
        var payment = await db.Payments.Include(p => p.Group).FirstOrDefaultAsync(p => p.Id == paymentId);
        if (payment is null || payment.Status != PaymentStatus.Pending) return;

        payment.Status = PaymentStatus.Failed;
        await db.SaveChangesAsync();
        await notifications.AddAsync(payment.StudentId, NotificationTypes.PaymentFailed, name: payment.Group!.Name,
            groupId: payment.GroupId,
            url: payment.CourseId is null ? $"/g/{payment.Group.Slug}/join" : $"/g/{payment.Group.Slug}/classroom/{payment.CourseId}");
        await notifications.AddForParentsAsync(payment.StudentId, NotificationTypes.PaymentFailed, payment.Group.Name, $"/parent/child/{payment.StudentId}/payments");
    }
}
