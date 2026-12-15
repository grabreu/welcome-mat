using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Identity.Services;
using WelcomeMat.Modules.Notifications.Email;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Features;

namespace WelcomeMat.IntegrationTests.Modules.Profiles.Features;

public class GetProfileTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly IEmailSender _emailSender = factory.Services.GetRequiredService<IEmailSender>();

    [Fact]
    public async Task GettingAProfileReturnsItsDetails()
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

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var completeOnboardingRequest = new CompleteOnboardingRequest("Gabriel", Theme.Dark);

        var completeOnboardingResponse = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            completeOnboardingRequest,
            TestContext.Current.CancellationToken);

        completeOnboardingResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var getProfileResponse = await _client.GetAsync(
            "/profiles/me",
            TestContext.Current.CancellationToken);

        getProfileResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var profile = await getProfileResponse.Content.ReadFromJsonAsync<ProfileDto>(TestContext.Current.CancellationToken);
        profile.ShouldNotBeNull();
        profile.IsOnboarded.ShouldBeTrue();
        profile.Email.ShouldBe(email);
        profile.DisplayName.ShouldBe(completeOnboardingRequest.DisplayName);
        profile.Theme.ShouldBe(completeOnboardingRequest.Theme);
    }

    [Fact]
    public async Task GettingAProfileBeforeOnboardingReturnsItAsNotOnboarded()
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

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var getProfileResponse = await _client.GetAsync(
            "/profiles/me",
            TestContext.Current.CancellationToken);

        getProfileResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var profile = await getProfileResponse.Content.ReadFromJsonAsync<ProfileDto>(TestContext.Current.CancellationToken);
        profile.ShouldNotBeNull();
        profile.IsOnboarded.ShouldBeFalse();
        profile.Email.ShouldBe(email);
        profile.DisplayName.ShouldBeNull();
        profile.Theme.ShouldBe(Theme.System);
    }

    [Fact]
    public async Task GettingAProfileWithoutATokenIsRejected()
    {
        var getProfileResponse = await _client.GetAsync(
            "/profiles/me",
            TestContext.Current.CancellationToken);

        getProfileResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
