using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Identity.Services;
using WelcomeMat.Modules.Notifications.Email;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Features;

namespace WelcomeMat.IntegrationTests.EndToEnd;

[Collection(nameof(IntegrationCollectionFixture))]
public partial class NewUserEndToEndTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly IEmailSender _emailSender = factory.Services.GetRequiredService<IEmailSender>();

    [Fact]
    public async Task SigningInANewUserAllowsCompletingOnboarding()
    {
        var email = $"{Guid.NewGuid()}@example.com";

        var startResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        startResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);

        var message = _emailSender.ReceivedCalls()
            .SelectMany(call => call.GetArguments())
            .OfType<EmailMessage>()
            .Single(m => m.To == email);
        var code = CodeRegex.Match(message.HtmlBody).Value;

        var completeResponse = await _client.PostAsJsonAsync(
            "/identity/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        completeResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var token = await completeResponse.Content.ReadFromJsonAsync<TokenDto>(TestJson.DefaultOptions, TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var onboardingResponse = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest("Gabriel", Theme.Dark),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        onboardingResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var profileResponse = await _client.GetAsync("/profiles/me", TestContext.Current.CancellationToken);

        profileResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var profile = await profileResponse.Content.ReadFromJsonAsync<ProfileDto>(TestJson.DefaultOptions, TestContext.Current.CancellationToken);
        profile.ShouldNotBeNull();
        profile.IsOnboarded.ShouldBeTrue();
        profile.Email.ShouldBe(email);
        profile.DisplayName.ShouldBe("Gabriel");
        profile.Theme.ShouldBe(Theme.Dark);
    }

    [GeneratedRegex(@"\b\d{6}\b")]
    private static partial Regex CodeRegex { get; }
}
