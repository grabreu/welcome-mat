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
public class CompleteEmailSignInTests(UsersComponentFixture fixture)
{
    [Fact]
    public async Task CompletingASignInReturnsAnAccessToken()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var code = await userManager.GenerateUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose);

        var result = await handler.Handle(
            new CompleteEmailSignInCommand(email, code),
            TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.AccessToken.ShouldNotBeNullOrWhiteSpace();

        await context.Entry(user).ReloadAsync(TestContext.Current.CancellationToken);
        user.EmailConfirmed.ShouldBeTrue();
    }

    [Fact]
    public async Task CompletingASignInAfterAMistypedCodeSucceeds()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var code = await userManager.GenerateUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose);

        var wrongCode = code == "000000" ? "111111" : "000000";

        var wrongResult = await handler.Handle(
            new CompleteEmailSignInCommand(email, wrongCode),
            TestContext.Current.CancellationToken);

        var result = await handler.Handle(
            new CompleteEmailSignInCommand(email, code),
            TestContext.Current.CancellationToken);

        wrongResult.IsError.ShouldBeTrue();
        result.IsSuccess.ShouldBeTrue();

        await context.Entry(user).ReloadAsync(TestContext.Current.CancellationToken);
        user.AccessFailedCount.ShouldBe(0);
    }

    [Fact]
    public async Task CompletingASignInForAnUnknownEmailIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();

        var email = $"{Guid.CreateVersion7()}@example.com";

        var result = await handler.Handle(
            new CompleteEmailSignInCommand(email, "123456"),
            TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInWithACodeAlreadyUsedIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var code = await userManager.GenerateUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose);

        var command = new CompleteEmailSignInCommand(email, code);

        var firstResult = await handler.Handle(command, TestContext.Current.CancellationToken);
        var secondResult = await handler.Handle(command, TestContext.Current.CancellationToken);

        firstResult.IsSuccess.ShouldBeTrue();
        secondResult.IsError.ShouldBeTrue();
        secondResult.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInAfterTooManyWrongCodesIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var code = await userManager.GenerateUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose);

        var wrongCode = code == "000000" ? "111111" : "000000";

        for (var attempt = 0; attempt < userManager.Options.Lockout.MaxFailedAccessAttempts; attempt++)
        {
            await handler.Handle(
                new CompleteEmailSignInCommand(email, wrongCode),
                TestContext.Current.CancellationToken);
        }

        var isLockedOut = await userManager.IsLockedOutAsync(user);

        var result = await handler.Handle(
            new CompleteEmailSignInCommand(email, code),
            TestContext.Current.CancellationToken);

        isLockedOut.ShouldBeTrue();
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }
}
