using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.IntegrationTests.TestSupport.Drivers;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Notifications.Email;

namespace WelcomeMat.IntegrationTests.Modules.Identity.Features;

[Collection(nameof(IntegrationCollectionFixture))]
public class StartEmailSignInTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly IEmailSender _emailSender = factory.Services.GetRequiredService<IEmailSender>();
    private readonly IdentityDriver _identity = new(factory);

    [Fact]
    public async Task StartingASignInWithANewEmailSendsACode()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);

        await _emailSender.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == email), Arg.Any<CancellationToken>());

        var user = await _identity.FindUserAsync(email);
        user.ShouldNotBeNull();
        user.EmailConfirmed.ShouldBeFalse();
    }

    [Fact]
    public async Task StartingASignInWithAnExistingEmailSendsACode()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        await _identity.CreateUserAsync(email);

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);

        await _emailSender.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == email), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task StartingASignInWithAnInvalidEmailIsRejected()
    {
        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest("not-an-email"),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestJson.DefaultOptions, TestContext.Current.CancellationToken);
        problemDetails.ShouldNotBeNull();
        problemDetails.Errors.ShouldContainKey("Email");
    }
}
