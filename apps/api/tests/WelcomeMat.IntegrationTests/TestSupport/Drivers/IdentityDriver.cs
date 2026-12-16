using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using WelcomeMat.Modules.Identity.Domain;
using WelcomeMat.Modules.Identity.Features;

namespace WelcomeMat.IntegrationTests.TestSupport.Drivers;

public class IdentityDriver(CustomWebApplicationFactory factory)
{
    public async Task CreateUserAsync(string email)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await userManager.CreateAsync(new ApplicationUser { UserName = email, Email = email });
    }

    public async Task<ApplicationUser?> FindUserAsync(string email)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        return await userManager.FindByEmailAsync(email);
    }

    public async Task<string> GenerateSignInCodeAsync(string email)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var user = await GetUserAsync(userManager, email);

        return await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, StartEmailSignInHandler.Purpose);
    }

    public async Task InvalidateSignInCodesAsync(string email)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var user = await GetUserAsync(userManager, email);

        await userManager.UpdateSecurityStampAsync(user);
    }

    public async Task LockOutAsync(string email)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var user = await GetUserAsync(userManager, email);

        for (var attempt = 0; attempt < userManager.Options.Lockout.MaxFailedAccessAttempts; attempt++)
        {
            await userManager.AccessFailedAsync(user);
        }
    }

    private static async Task<ApplicationUser> GetUserAsync(UserManager<ApplicationUser> userManager, string email)
    {
        return await userManager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException($"No user was found with the email {email}.");
    }
}
