using System.Security.Claims;
using Duende.IdentityModel;
using IdentityService.Data;
using IdentityService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IdentityService;

public class SeedData
{
    public static void EnsureSeedData(WebApplication app)
    {
        using var scope = app.Services
            .GetRequiredService<IServiceScopeFactory>()
            .CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        context.Database.Migrate();

        var userMgr = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roleMgr = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        // Ensure Admin role exists
        if (!roleMgr.RoleExistsAsync("Admin").Result)
        {
            EnsureSuccess(
                roleMgr.CreateAsync(new IdentityRole("Admin")).Result);
        }

        // Ensure Alice exists
        var alice = EnsureUser(
            userMgr,
            "alice",
            "AliceSmith@example.com",
            "Pass123$",
            [
                new Claim(JwtClaimTypes.Name, "Alice Smith"),
                new Claim(JwtClaimTypes.GivenName, "Alice"),
                new Claim(JwtClaimTypes.FamilyName, "Smith"),
                new Claim(JwtClaimTypes.WebSite, "http://alice.example.com")
            ]);

        // Ensure Alice has the Admin role
        if (!userMgr.IsInRoleAsync(alice, "Admin").Result)
        {
            EnsureSuccess(
                userMgr.AddToRoleAsync(alice, "Admin").Result);
        }

        // Ensure Bob exists
        EnsureUser(
            userMgr,
            "bob",
            "BobSmith@example.com",
            "Pass123$",
            [
                new Claim(JwtClaimTypes.Name, "Bob Smith"),
                new Claim(JwtClaimTypes.GivenName, "Bob"),
                new Claim(JwtClaimTypes.FamilyName, "Smith"),
                new Claim(JwtClaimTypes.WebSite, "http://bob.example.com"),
                new Claim("location", "somewhere")
            ]);

        Log.Information("Identity database initialization completed");
    }

    private static ApplicationUser EnsureUser(
        UserManager<ApplicationUser> userMgr,
        string username,
        string email,
        string password,
        Claim[] claims)
    {
        var user = userMgr.FindByNameAsync(username).Result;

        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                EmailConfirmed = true
            };

            EnsureSuccess(
                userMgr.CreateAsync(user, password).Result);

            Log.Information("{Username} created", username);
        }
        else
        {
            Log.Debug("{Username} already exists", username);
        }

        // Ensure missing claims are added
        var existingClaims = userMgr.GetClaimsAsync(user).Result;

        var missingClaims = claims
            .Where(claim => !existingClaims.Any(existing =>
                existing.Type == claim.Type &&
                existing.Value == claim.Value))
            .ToList();

        if (missingClaims.Count > 0)
        {
            EnsureSuccess(
                userMgr.AddClaimsAsync(user, missingClaims).Result);
        }

        return user;
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                    result.Errors.Select(e => e.Description)));
        }
    }
}