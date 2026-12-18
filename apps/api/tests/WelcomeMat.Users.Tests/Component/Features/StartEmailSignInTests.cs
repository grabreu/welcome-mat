using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using WelcomeMat.Users.Contracts.Events;
using WelcomeMat.Users.Features;
using WelcomeMat.Users.Identity;
using WelcomeMat.Users.Tests.Component.TestSupport;

namespace WelcomeMat.Users.Tests.Component.Features;

[Collection(nameof(ComponentCollectionFixture))]
public class StartEmailSignInTests(UsersComponentFixture fixture)
{
    [Fact]
    public async Task StartingASignInWithANewEmailSendsACode()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<StartEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var events = scope.ServiceProvider.GetRequiredService<PublishedEvents>();

        var email = $"{Guid.CreateVersion7()}@example.com";

        var result = await handler.Handle(
            new StartEmailSignInCommand(email),
            TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();

        var user = await userManager.FindByEmailAsync(email);
        user.ShouldNotBeNull();
        user.EmailConfirmed.ShouldBeFalse();

        var @event = events.Of<EmailSignInStartedEvent>().Single(e => e.Email == email);
        var isCodeValid = await userManager.VerifyUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose,
            @event.Code);
        isCodeValid.ShouldBeTrue();
    }

    [Fact]
    public async Task StartingASignInWithAnExistingEmailSendsACode()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<StartEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var events = scope.ServiceProvider.GetRequiredService<PublishedEvents>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var result = await handler.Handle(
            new StartEmailSignInCommand(email),
            TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();

        var @event = events.Of<EmailSignInStartedEvent>().Single(e => e.Email == email);
        var isCodeValid = await userManager.VerifyUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose,
            @event.Code);
        isCodeValid.ShouldBeTrue();
    }
}
