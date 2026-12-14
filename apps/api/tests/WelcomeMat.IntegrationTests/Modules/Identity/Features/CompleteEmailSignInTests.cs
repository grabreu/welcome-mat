using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Identity.Services;
using WelcomeMat.Modules.Notifications.Email;

namespace WelcomeMat.IntegrationTests.Modules.Identity.Features;

public class CompleteEmailSignInTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly IEmailSender _emailSender = factory.Services.GetRequiredService<IEmailSender>();

    [Fact]
    public async Task CompletingASignInReturnsAnAccessToken()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var startEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        startEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var code = _emailSender.SentCode();

        var completeEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestContext.Current.CancellationToken);

        completeEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var token = await completeEmailSignInResponse.Content.ReadFromJsonAsync<TokenDto>(TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();
        token.AccessToken.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task CompletingASignInWithInvalidDataIsRejected()
    {
        var completeEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest("not-an-email", "123456"),
            TestContext.Current.CancellationToken);

        completeEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await completeEmailSignInResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("Email");

        await _emailSender.DidNotReceive().SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CompletingASignInWithAWrongCodeIsRejected()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var startEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        startEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var code = _emailSender.SentCode();
        var wrongCode = code == "000000" ? "111111" : "000000";

        var completeEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, wrongCode),
            TestContext.Current.CancellationToken);

        completeEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInForAnEmailThatDoesNotExistIsRejected()
    {
        var completeEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest($"{Guid.NewGuid()}@example.com", "123456"),
            TestContext.Current.CancellationToken);

        completeEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInWithAUsedCodeIsRejected()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var startEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        startEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var code = _emailSender.SentCode();

        var firstCompleteEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestContext.Current.CancellationToken);
        firstCompleteEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var secondCompleteEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestContext.Current.CancellationToken);
        secondCompleteEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
