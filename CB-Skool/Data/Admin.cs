namespace CB_Skool.Data;

/// <summary>One row per payment method (instapay, fawry, wallet, card). Keys are stored encrypted with ASP.NET Data Protection.</summary>
public class ProviderSetting
{
    public int Id { get; set; }
    public string MethodId { get; set; } = "";
    public bool IsEnabled { get; set; }
    public string? MerchantIdProtected { get; set; }
    public string? ApiKeyProtected { get; set; }
    public string? SecretKeyProtected { get; set; }
    public DateTime? UpdatedUtc { get; set; }
}

/// <summary>A webhook call a provider made that could not be used (bad signature, unknown payment, error). Written by the provider code.</summary>
public class WebhookFailure
{
    public int Id { get; set; }
    public string MethodId { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public string Reason { get; set; } = "";
    public string? PayloadExcerpt { get; set; }
}
