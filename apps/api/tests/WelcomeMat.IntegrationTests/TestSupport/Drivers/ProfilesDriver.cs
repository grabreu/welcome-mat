using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Persistence;

namespace WelcomeMat.IntegrationTests.TestSupport.Drivers;

public class ProfilesDriver(CustomWebApplicationFactory factory)
{
    public async Task CreateProfileAsync(Guid userId, string displayName, Theme theme)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ProfilesDbContext>();

        dbContext.Profiles.Add(new Profile { UserId = userId, DisplayName = displayName, Theme = theme });
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    public async Task<Profile?> FindProfileAsync(Guid userId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ProfilesDbContext>();

        return await dbContext.Profiles.SingleOrDefaultAsync(x => x.UserId == userId, TestContext.Current.CancellationToken);
    }
}
