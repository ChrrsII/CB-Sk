using CB_Skool.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

public record ProviderKeys(string? MerchantId, string? ApiKey, string? SecretKey);

/// <summary>Which payment methods are switched on (X5), and the provider keys, which are stored encrypted.</summary>
public class ProviderSettingsService(IDbContextFactory<AppDbContext> factory, IDataProtectionProvider protection, IHostEnvironment env)
{
    public static readonly string[] MethodIds = ["instapay", "fawry", "wallet", "card"];

    private readonly IDataProtector protector = protection.CreateProtector("ClassBridge.ProviderKeys");
    private readonly object gate = new();
    private Dictionary<string, bool> cache = [];
    private DateTime loadedUtc = DateTime.MinValue;

    /// <summary>With no saved row a method is on in Development (the sandbox provider) and off elsewhere.</summary>
    public bool IsEnabled(string methodId)
    {
        lock (gate)
        {
            if (DateTime.UtcNow - loadedUtc > TimeSpan.FromSeconds(30))
            {
                using var db = factory.CreateDbContext();
                cache = db.ProviderSettings.AsNoTracking().ToDictionary(s => s.MethodId, s => s.IsEnabled);
                loadedUtc = DateTime.UtcNow;
            }
            return cache.TryGetValue(methodId, out var on) ? on : env.IsDevelopment();
        }
    }

    public void Refresh()
    {
        lock (gate) loadedUtc = DateTime.MinValue;
    }

    public string Protect(string value) => protector.Protect(value);

    public string? Unprotect(string? value)
    {
        if (string.IsNullOrEmpty(value)) return null;
        try { return protector.Unprotect(value); }
        catch (System.Security.Cryptography.CryptographicException) { return null; }
    }

    /// <summary>For the provider code: the saved keys of a method.</summary>
    public async Task<ProviderKeys?> GetKeysAsync(string methodId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var s = await db.ProviderSettings.AsNoTracking().FirstOrDefaultAsync(x => x.MethodId == methodId);
        return s is null ? null : new ProviderKeys(Unprotect(s.MerchantIdProtected), Unprotect(s.ApiKeyProtected), Unprotect(s.SecretKeyProtected));
    }

    /// <summary>For the provider code: record a webhook call that could not be used, so admins can see it in X5.</summary>
    public async Task LogWebhookFailureAsync(string methodId, string reason, string? payload = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        db.WebhookFailures.Add(new WebhookFailure
        {
            MethodId = methodId,
            Reason = reason.Length > 300 ? reason[..300] : reason,
            PayloadExcerpt = payload is null ? null : (payload.Length > 500 ? payload[..500] : payload)
        });
        await db.SaveChangesAsync();
    }
}
