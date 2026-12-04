using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>CSV download for the platform admin payments screen (X4).</summary>
public static class AdminExports
{
    public static IQueryable<Payment> FilterPayments(AppDbContext db, string? status, string? method, string? from, string? to)
    {
        var q = db.Payments.AsQueryable();
        if (Enum.TryParse<PaymentStatus>(status, out var s)) q = q.Where(p => p.Status == s);
        if (!string.IsNullOrEmpty(method)) q = q.Where(p => p.Method == method);
        if (DateTime.TryParse(from, out var f)) { var fu = DateTime.SpecifyKind(f.Date, DateTimeKind.Utc); q = q.Where(p => p.CreatedUtc >= fu); }
        if (DateTime.TryParse(to, out var t)) { var tu = DateTime.SpecifyKind(t.Date.AddDays(1), DateTimeKind.Utc); q = q.Where(p => p.CreatedUtc < tu); }
        return q.OrderByDescending(p => p.CreatedUtc);
    }

    public static void MapAdminExports(this WebApplication app)
    {
        app.MapGet("/admin/payments.csv", async (string? status, string? method, string? from, string? to, AppDbContext db) =>
        {
            var list = await FilterPayments(db, status, method, from, to).Include(p => p.Group).Take(20000).ToListAsync();
            var rows = new List<string[]> { new[] { "Date (UTC)", "Group", "Provider", "Gross", "Fee (10%)", "Provider charge", "Currency", "Status", "Reference" } };
            foreach (var p in list)
                rows.Add([(p.PaidUtc ?? p.CreatedUtc).ToString("yyyy-MM-dd HH:mm"), p.Group?.Name ?? "", p.Method,
                    (p.GrossMinor / 100m).ToString("0.00"), (p.FeeMinor / 100m).ToString("0.00"), (p.ProviderChargeMinor / 100m).ToString("0.00"),
                    p.Currency, p.Status.ToString(), p.ProviderRef ?? ""]);
            return StaffExports.Csv(rows, "payments.csv");
        }).RequireAuthorization("PlatformAdmin");
    }
}
