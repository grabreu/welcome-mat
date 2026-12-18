using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;
using WelcomeMat.Api.Tests.Subcutaneous.TestSupport;
using WelcomeMat.Email;
using WelcomeMat.Users.Features;

namespace WelcomeMat.Api.Tests.Subcutaneous.Scenarios;

[Collection(nameof(SubcutaneousCollectionFixture))]
public class EmailSignInTests(WelcomeMatWebApplicationFactory factory)
{
    [Fact]
    public async Task SigningInANewUserAllowsCompletingOnboarding()
    {
        using var client = factory.CreateClient();
        var inbox = factory.Services.GetRequiredService<EmailInbox>();

        var email = $"{Guid.CreateVersion7()}@example.com";

        var startResponse = await client.PostAsJsonAsync(
            "/auth/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        startResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);

        var completeResponse = await client.PostAsJsonAsync(
            "/auth/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, inbox.CodeSentTo(email)),
            TestContext.Current.CancellationToken);

        completeResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var token = await completeResponse.Content.ReadFromJsonAsync<TokenDto>(TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var onboardingResponse = await client.PostAsJsonAsync(
            "/users/me/onboarding",
            new CompleteOnboardingRequest("Gabriel"),
            TestContext.Current.CancellationToken);

        onboardingResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var currentUser = await client.GetFromJsonAsync<CurrentUserDto>(
            "/users/me",
            TestContext.Current.CancellationToken);

        currentUser.ShouldNotBeNull();
        currentUser.Email.ShouldBe(email);
        currentUser.DisplayName.ShouldBe("Gabriel");
        currentUser.IsOnboarded.ShouldBeTrue();
    }

    [Fact]
    public async Task SigningInAgainKeepsTheProfile()
    {
        using var client = factory.CreateClient();
        var inbox = factory.Services.GetRequiredService<EmailInbox>();

        var email = $"{Guid.CreateVersion7()}@example.com";

        await client.PostAsJsonAsync(
            "/auth/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        var completeResponse = await client.PostAsJsonAsync(
            "/auth/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, inbox.CodeSentTo(email)),
            TestContext.Current.CancellationToken);

        var token = await completeResponse.Content.ReadFromJsonAsync<TokenDto>(TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        await client.PostAsJsonAsync(
            "/users/me/onboarding",
            new CompleteOnboardingRequest("Gabriel"),
            TestContext.Current.CancellationToken);

        client.DefaultRequestHeaders.Authorization = null;

        await client.PostAsJsonAsync(
            "/auth/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        completeResponse = await client.PostAsJsonAsync(
            "/auth/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, inbox.CodeSentTo(email)),
            TestContext.Current.CancellationToken);

        token = await completeResponse.Content.ReadFromJsonAsync<TokenDto>(TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var currentUser = await client.GetFromJsonAsync<CurrentUserDto>(
            "/users/me",
            TestContext.Current.CancellationToken);

        currentUser.ShouldNotBeNull();
        currentUser.Email.ShouldBe(email);
        currentUser.DisplayName.ShouldBe("Gabriel");
        currentUser.IsOnboarded.ShouldBeTrue();
    }

    [Fact]
    public async Task StartingASignInWhenTheEmailCannotBeSentIsUnavailable()
    {
        using var client = factory.CreateClient();
        factory.Services.GetRequiredService<EmailInbox>().Sender
            .SendAsync(Arg.Is<EmailMessage>(m => m.To == "offline@example.com"), Arg.Any<CancellationToken>())
            .ThrowsAsync(new IOException("SMTP is down."));

        var response = await client.PostAsJsonAsync(
            "/auth/sign-in/email/start",
            new StartEmailSignInRequest("offline@example.com"),
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
    }
}
