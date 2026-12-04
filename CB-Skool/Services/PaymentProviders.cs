using CB_Skool.Data;

namespace CB_Skool.Services;

public record PaymentMethodInfo(string Id, string LocKey);

public static class PaymentMethods
{
    public const string Instapay = "instapay";
    public const string Fawry = "fawry";
    public const string Wallet = "wallet";
    public const string Card = "card";

    public static readonly PaymentMethodInfo[] All =
    [
        new(Instapay, "pay.method.instapay"),
        new(Fawry, "pay.method.fawry"),
        new(Wallet, "pay.method.wallet"),
        new(Card, "pay.method.card")
    ];
}

/// <summary>
/// One class per payment provider (the real ones are added in the payment step). A provider creates the checkout for a payment
/// and later confirms it through a webhook that calls PaymentService.MarkPaidAsync or MarkFailedAsync.
/// </summary>
public interface IPaymentProvider
{
    string Id { get; }
    bool Supports(string method);

    /// <summary>Returns the address to send the student to (the provider's page, or a local page for the sandbox).</summary>
    Task<string> StartCheckoutAsync(Payment payment, string returnUrl);
}

public class PaymentProviderRegistry(IEnumerable<IPaymentProvider> providers, ProviderSettingsService settings)
{
    /// <summary>A method is offered only when a provider supports it and a platform admin has it switched on (X5).</summary>
    public IPaymentProvider? Find(string method) =>
        settings.IsEnabled(method) ? providers.FirstOrDefault(p => p.Supports(method)) : null;

    public IEnumerable<PaymentMethodInfo> AvailableMethods => PaymentMethods.All.Where(m => Find(m.Id) is not null);
}

/// <summary>Development only: sends the student to /dev/pay where you choose Paid or Failed. Replace with real providers.</summary>
public class SandboxPaymentProvider : IPaymentProvider
{
    public string Id => "sandbox";

    public bool Supports(string method) => PaymentMethods.All.Any(m => m.Id == method);

    public Task<string> StartCheckoutAsync(Payment payment, string returnUrl) =>
        Task.FromResult($"/dev/pay/{payment.Id}?returnUrl={Uri.EscapeDataString(returnUrl)}");
}
