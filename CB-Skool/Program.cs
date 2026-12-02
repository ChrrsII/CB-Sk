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
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));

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
    .AddPolicy("Teacher", p => p.RequireClaim(AppClaimsFactory.AccountTypeClaim, "Teacher"))
    .AddPolicy("Parent", p => p.RequireClaim(AppClaimsFactory.AccountTypeClaim, "Parent"));

// App services.
// Password-reset email: real SMTP when Email:Host is configured (use User Secrets), otherwise the link is only logged.
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
if (!string.IsNullOrWhiteSpace(builder.Configuration["Email:Host"]))
    builder.Services.AddSingleton<IEmailSender<AppUser>, SmtpEmailSender>();
else
    builder.Services.AddSingleton<IEmailSender<AppUser>, DevEmailSender>();
builder.Services.AddScoped<RegistrationService>();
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

app.MapPost("/logout", async ([FromForm] string? returnUrl, SignInManager<AppUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.LocalRedirect("/");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
