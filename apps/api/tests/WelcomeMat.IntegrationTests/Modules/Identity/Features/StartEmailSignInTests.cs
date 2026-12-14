using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Notifications.Email;

namespace WelcomeMat.IntegrationTests.Modules.Identity.Features;

public class StartEmailSignInTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly IEmailSender _emailSender = factory.Services.GetRequiredService<IEmailSender>();

    [Fact]
    public async Task StartingASignInWithANewEmailSendsACode()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var startEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        startEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        await _emailSender.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == email), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task StartingASignInWithAnExistingEmailSendsACode()
    {
        var email = $"{Guid.NewGuid()}@example.com";
        var startEmailSignInRequest = new StartEmailSignInRequest(email);

        var firstStartEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            startEmailSignInRequest,
            TestContext.Current.CancellationToken);

        firstStartEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var secondStartEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            startEmailSignInRequest,
            TestContext.Current.CancellationToken);

        secondStartEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        await _emailSender.Received(2).SendAsync(Arg.Is<EmailMessage>(m => m.To == email), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task StartingASignInWithAnInvalidEmailIsRejected()
    {
        var startEmailSignInResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest("not-an-email"),
            TestContext.Current.CancellationToken);

        startEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await startEmailSignInResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("Email");

        await _emailSender.DidNotReceive().SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }
}
