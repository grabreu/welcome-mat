using System.Net;
using Microsoft.AspNetCore.Mvc;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.IntegrationTests.TestSupport.Drivers;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Features;

namespace WelcomeMat.IntegrationTests.Modules.Profiles.Features;

[Collection(nameof(IntegrationCollectionFixture))]
public class CompleteOnboardingTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly ProfilesDriver _profiles = new(factory);

    [Fact]
    public async Task CompletingOnboardingSavesTheProfile()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";
        _client.DefaultRequestHeaders.Authorization = TestTokens.Bearer(userId, email);

        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest("Gabriel", Theme.Dark),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var profile = await _profiles.FindProfileAsync(userId);
        profile.ShouldNotBeNull();
        profile.DisplayName.ShouldBe("Gabriel");
        profile.Theme.ShouldBe(Theme.Dark);
    }

    [Fact]
    public async Task CompletingOnboardingTrimsTheDisplayName()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";
        _client.DefaultRequestHeaders.Authorization = TestTokens.Bearer(userId, email);

        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest(" Gabriel ", Theme.Dark),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var profile = await _profiles.FindProfileAsync(userId);
        profile.ShouldNotBeNull();
        profile.DisplayName.ShouldBe("Gabriel");
    }

    [Fact]
    public async Task CompletingOnboardingWithoutATokenIsRejected()
    {
        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest("Gabriel", Theme.Dark),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingOnboardingWithInvalidDataIsRejected()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";
        _client.DefaultRequestHeaders.Authorization = TestTokens.Bearer(userId, email);

        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest(string.Empty, Theme.Dark),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestJson.DefaultOptions, TestContext.Current.CancellationToken);
        problemDetails.ShouldNotBeNull();
        problemDetails.Errors.ShouldContainKey("DisplayName");
    }

    [Fact]
    public async Task CompletingOnboardingForAnAlreadyOnboardedUserIsRejected()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";
        _client.DefaultRequestHeaders.Authorization = TestTokens.Bearer(userId, email);

        await _profiles.CreateProfileAsync(userId, "Gabriel", Theme.Dark);

        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest("Maria", Theme.Light),
            TestJson.DefaultOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);

        var profile = await _profiles.FindProfileAsync(userId);
        profile.ShouldNotBeNull();
        profile.DisplayName.ShouldBe("Gabriel");
        profile.Theme.ShouldBe(Theme.Dark);
    }
}
