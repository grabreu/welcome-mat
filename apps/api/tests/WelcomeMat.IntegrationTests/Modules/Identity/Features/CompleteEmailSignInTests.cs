using System.Net;
using Microsoft.AspNetCore.Mvc;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.IntegrationTests.TestSupport.Drivers;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Identity.Services;

namespace WelcomeMat.IntegrationTests.Modules.Identity.Features;

[Collection(nameof(IntegrationCollectionFixture))]
public class CompleteEmailSignInTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly IdentityDriver _identity = new(factory);

    [Fact]
    public async Task CompletingASignInReturnsAnAccessToken()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        await _identity.CreateUserAsync(email);
        var code = await _identity.GenerateSignInCodeAsync(email);
        var userBefore = await _identity.FindUserAsync(email);
        userBefore.ShouldNotBeNull();

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var token = await response.Content.ReadFromJsonAsync<TokenDto>(TestJson.DefaultOptions, TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();
        token.AccessToken.ShouldNotBeNullOrWhiteSpace();

        var userAfter = await _identity.FindUserAsync(email);
        userAfter.ShouldNotBeNull();
        userAfter.EmailConfirmed.ShouldBeTrue();
        userAfter.SecurityStamp.ShouldNotBe(userBefore.SecurityStamp);
    }

    [Fact]
    public async Task CompletingASignInWithInvalidDataIsRejected()
    {
        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest("not-an-email", "123456"),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestJson.DefaultOptions, TestContext.Current.CancellationToken);
        problemDetails.ShouldNotBeNull();
        problemDetails.Errors.ShouldContainKey("Email");
    }

    [Fact]
    public async Task CompletingASignInWithAWrongCodeIsRejected()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        await _identity.CreateUserAsync(email);
        var code = await _identity.GenerateSignInCodeAsync(email);
        var wrongCode = code == "000000" ? "111111" : "000000";

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, wrongCode),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);

        var user = await _identity.FindUserAsync(email);
        user.ShouldNotBeNull();
        user.AccessFailedCount.ShouldBe(1);
    }

    [Fact]
    public async Task CompletingASignInForAnEmailThatDoesNotExistIsRejected()
    {
        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest($"{Guid.NewGuid()}@example.com", "123456"),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInWithAnInvalidatedCodeIsRejected()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        await _identity.CreateUserAsync(email);
        var code = await _identity.GenerateSignInCodeAsync(email);
        await _identity.InvalidateSignInCodesAsync(email);

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInForALockedOutUserIsRejected()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        await _identity.CreateUserAsync(email);
        var code = await _identity.GenerateSignInCodeAsync(email);
        await _identity.LockOutAsync(email);

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
