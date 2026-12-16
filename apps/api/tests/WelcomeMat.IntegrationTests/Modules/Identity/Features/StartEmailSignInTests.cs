using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.Modules.Identity.Domain;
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

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);

        await _emailSender.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == email), Arg.Any<CancellationToken>());

        await using var scope = Factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(email);
        user.ShouldNotBeNull();
        user.EmailConfirmed.ShouldBeFalse();
    }

    [Fact]
    public async Task StartingASignInWithAnExistingEmailSendsACode()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };
            await userManager.CreateAsync(user);
        }

        var response = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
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
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("Email");

        await _emailSender.DidNotReceive().SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }
}
