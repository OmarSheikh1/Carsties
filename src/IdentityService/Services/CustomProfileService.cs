using System.Security.Claims;
using Duende.IdentityModel;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using IdentityService.Models;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Services;

public class CustomProfileService(UserManager<ApplicationUser> userManager) : IProfileService
{
    public async Task GetProfileDataAsync(ProfileDataRequestContext context, CancellationToken ct)
    {
        var user = await userManager.GetUserAsync(context.Subject)
                   ?? throw new InvalidOperationException("User not found");

        var claims = new List<Claim>
        {
            new("username", user.UserName ?? string.Empty),
            new(JwtClaimTypes.Email, user.Email ?? string.Empty),
        };

        // 1. Add all direct user claims (including JwtClaimTypes.Name if present)
        var userClaims = await userManager.GetClaimsAsync(user);
        claims.AddRange(userClaims);

        // 2. Add all user roles and role-specific claims
        var roles = await userManager.GetRolesAsync(user);
        foreach (var roleName in roles)
        {
            claims.Add(new Claim(JwtClaimTypes.Role, roleName));
        }

        // 3. Avoid duplicate claims if the same claim type/value exists in multiple places
        var distinctClaims = claims
            .GroupBy(c => new { c.Type, c.Value })
            .Select(g => g.First());

        context.IssuedClaims.AddRange(distinctClaims);
    }


    public Task IsActiveAsync(IsActiveContext context, CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}