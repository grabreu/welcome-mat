using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.Modules.Identity.Domain;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Identity.Services;

namespace WelcomeMat.IntegrationTests.Modules.Identity.Features;

public class CompleteEmailSignInTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CompletingASignInReturnsAnAccessToken()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var code = string.Empty;
        var securityStamp = string.Empty;
        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };
            await userManager.CreateAsync(user);
            code = await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, StartEmailSignInHandler.Purpose);
            securityStamp = user.SecurityStamp;
        }

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var token = await response.Content.ReadFromJsonAsync<TokenDto>(TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();
        token.AccessToken.ShouldNotBeNullOrWhiteSpace();

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByEmailAsync(email);
            user.ShouldNotBeNull();
            user.EmailConfirmed.ShouldBeTrue();
            user.SecurityStamp.ShouldNotBe(securityStamp);
        }
    }

    [Fact]
    public async Task CompletingASignInWithInvalidDataIsRejected()
    {
        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest("not-an-email", "123456"),
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("Email");
    }

    [Fact]
    public async Task CompletingASignInWithAWrongCodeIsRejected()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var code = string.Empty;
        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };
            await userManager.CreateAsync(user);
            code = await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, StartEmailSignInHandler.Purpose);
        }

        var wrongCode = code == "000000" ? "111111" : "000000";

        var completeEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, wrongCode),
            TestContext.Current.CancellationToken);

        completeEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByEmailAsync(email);
            user.ShouldNotBeNull();
            user.AccessFailedCount.ShouldBe(1);
        }
    }

    [Fact]
    public async Task CompletingASignInForAnEmailThatDoesNotExistIsRejected()
    {
        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest($"{Guid.NewGuid()}@example.com", "123456"),
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInWithAnInvalidatedCodeIsRejected()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var code = string.Empty;
        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };
            await userManager.CreateAsync(user);
            code = await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, StartEmailSignInHandler.Purpose);
            await userManager.UpdateSecurityStampAsync(user);
        }

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInForALockedOutUserIsRejected()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var code = string.Empty;
        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };
            await userManager.CreateAsync(user);
            code = await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, StartEmailSignInHandler.Purpose);

            for (var attempt = 0; attempt < userManager.Options.Lockout.MaxFailedAccessAttempts; attempt++)
            {
                await userManager.AccessFailedAsync(user);
            }
        }

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
