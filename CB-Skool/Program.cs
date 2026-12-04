using System.Security.Claims;
using CB_Skool.Components;
using CB_Skool.Data;
using CB_Skool.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Blazor (interactive server rendering; the sign-in and register pages are static server-rendered forms).
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Database.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
// A factory for long-lived interactive components (chat, bell) plus a scoped context for everything else (Identity, static pages).
builder.Services.AddDbContextFactory<AppDbContext>(o => o.UseSqlServer(connectionString));
builder.Services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

// Identity.
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(o =>
    {
        o.DefaultScheme = IdentityConstants.ApplicationScheme;
        o.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.AddIdentityCore<AppUser>(o =>
    {
        o.Password.RequiredLength = 8;
        o.Password.RequireDigit = false;
        o.Password.RequireLowercase = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        // Email uniqueness is enforced by a filtered index and RegistrationService,
        // because unclaimed parent accounts have no email yet.
        o.User.RequireUniqueEmail = false;
        o.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager()
    .AddClaimsPrincipalFactory<AppClaimsFactory>()
    .AddDefaultTokenProviders();

builder.Services.Configure<DataProtectionTokenProviderOptions>(o => o.TokenLifespan = TimeSpan.FromHours(1));
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/login";
    o.ExpireTimeSpan = TimeSpan.FromDays(14);
    o.SlidingExpiration = true;
});

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Member", p => p.RequireClaim(AppClaimsFactory.AccountTypeClaim, "Teacher", "Student"))
    .AddPolicy("Student", p => p.RequireClaim(AppClaimsFactory.AccountTypeClaim, "Student"))
    .AddPolicy("Teacher", p => p.RequireClaim(AppClaimsFactory.AccountTypeClaim, "Teacher"))
    .AddPolicy("Parent", p => p.RequireClaim(AppClaimsFactory.AccountTypeClaim, "Parent"))
    .AddPolicy("PlatformAdmin", p => p.RequireClaim(AppClaimsFactory.PlatformAdminClaim, "true"));

// Re-check the security stamp every minute, so disabling an account or changing a password signs the person out quickly.
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));

// App services.
// Password-reset email: real SMTP when Email:Host is configured (use User Secrets), otherwise the link is only logged.
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
if (!string.IsNullOrWhiteSpace(builder.Configuration["Email:Host"]))
    builder.Services.AddSingleton<IEmailSender<AppUser>, SmtpEmailSender>();
else
    builder.Services.AddSingleton<IEmailSender<AppUser>, DevEmailSender>();
builder.Services.AddScoped<RegistrationService>();
builder.Services.AddSingleton<LiveEvents>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<JoinService>();
builder.Services.AddScoped<GroupService>();
builder.Services.AddScoped<WorkService>();
builder.Services.AddScoped<AttachmentService>();
builder.Services.AddScoped<AvatarService>();
builder.Services.AddScoped<RosterService>();
builder.Services.AddScoped<WorkNotifier>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddHostedService<BackgroundJobs>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddSingleton<ProviderSettingsService>();
builder.Services.AddSingleton<PaymentProviderRegistry>();
// Real providers (Instapay, Fawry, wallets, cards) are registered here as IPaymentProvider when they are built.
if (builder.Environment.IsDevelopment())
    builder.Services.AddSingleton<IPaymentProvider, SandboxPaymentProvider>();
builder.Services.AddScoped<Loc>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Applies migrations at startup in development. Create the first one with:
    //   dotnet ef migrations add Initial
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// Arabic is the default language; the cookie set by /culture switches to English.
app.UseRequestLocalization(o => o
    .SetDefaultCulture("ar")
    .AddSupportedCultures(Loc.Supported)
    .AddSupportedUICultures(Loc.Supported));

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Language switch: /culture?lang=en&returnUrl=/login
app.MapGet("/culture", (string lang, string? returnUrl, HttpContext http) =>
{
    if (Loc.Supported.Contains(lang))
    {
        http.Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(lang)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true, SameSite = SameSiteMode.Lax });
    }

    var local = !string.IsNullOrEmpty(returnUrl) && returnUrl[0] == '/'
        && (returnUrl.Length == 1 || (returnUrl[1] != '/' && returnUrl[1] != '\\'));
    return Results.LocalRedirect(local ? returnUrl! : "/");
});

// Opening a notification marks it read, then goes to its screen.
app.MapGet("/notifications/{id:int}/open", async (int id, HttpContext http, AppDbContext db, LiveEvents live) =>
{
    var me = http.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (me is null) return Results.Redirect("/login");

    var n = await db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.RecipientId == me);
    if (n is null) return Results.LocalRedirect("/notifications");

    if (n.ReadUtc is null)
    {
        n.ReadUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        live.Notify(me);
    }

    var url = n.Url;
    var local = !string.IsNullOrEmpty(url) && url[0] == '/' && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'));
    return Results.LocalRedirect(local ? url! : "/notifications");
}).RequireAuthorization();

app.MapPost("/logout", async ([FromForm] string? returnUrl, SignInManager<AppUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.LocalRedirect("/");
});

app.MapStaffExports();
app.MapAdminExports();
app.MapAttachments();
app.MapAvatars();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
