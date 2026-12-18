using Desfecho;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using WelcomeMat.Users.Data;
using WelcomeMat.Users.Features;
using WelcomeMat.Users.Identity;
using WelcomeMat.Users.Tests.Component.TestSupport;

namespace WelcomeMat.Users.Tests.Component.Features;

[Collection(nameof(ComponentCollectionFixture))]
public class CompleteOnboardingTests(UsersComponentFixture fixture)
{
    [Fact]
    public async Task CompletingOnboardingSavesTheProfile()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteOnboardingHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var result = await handler.Handle(
            new CompleteOnboardingCommand(user.Id, "Gabriel"),
            TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();

        await context.Entry(user).ReloadAsync(TestContext.Current.CancellationToken);
        user.DisplayName.ShouldBe("Gabriel");
        user.OnboardedAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task CompletingOnboardingForAnAlreadyOnboardedUserIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteOnboardingHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = "Gabriel",
            OnboardedAt = DateTimeOffset.UtcNow
        };
        await userManager.CreateAsync(user);

        var result = await handler.Handle(
            new CompleteOnboardingCommand(user.Id, "Maria"),
            TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Conflict);
        user.DisplayName.ShouldBe("Gabriel");
    }

    [Fact]
    public async Task CompletingOnboardingForAUserThatDoesNotExistIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteOnboardingHandler>();

        var result = await handler.Handle(
            new CompleteOnboardingCommand(Guid.CreateVersion7(), "Gabriel"),
            TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }
}
