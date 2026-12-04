using System.Security.Claims;
using CB_Skool.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CB_Skool.Services;

/// <summary>Adds the account type to the sign-in cookie so policies can check it without a database call.</summary>
public class AppClaimsFactory(UserManager<AppUser> users, IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<AppUser>(users, options)
{
    public const string AccountTypeClaim = "account_type";
    public const string PlatformAdminClaim = "platform_admin";

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(AccountTypeClaim, user.AccountType.ToString()));
        identity.AddClaim(new Claim("display_name", user.DisplayName));
        identity.AddClaim(new Claim("time_zone", user.TimeZone));
        if (user.IsPlatformAdmin) identity.AddClaim(new Claim(PlatformAdminClaim, "true"));
        return identity;
    }
}
