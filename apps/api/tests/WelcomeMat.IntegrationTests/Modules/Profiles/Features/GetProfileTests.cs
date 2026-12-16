using System.Net;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.IntegrationTests.TestSupport.Drivers;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Features;

namespace WelcomeMat.IntegrationTests.Modules.Profiles.Features;

[Collection(nameof(IntegrationCollectionFixture))]
public class GetProfileTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly ProfilesDriver _profiles = new(factory);

    [Fact]
    public async Task GettingAProfileReturnsItsDetails()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";
        _client.DefaultRequestHeaders.Authorization = TestTokens.Bearer(userId, email);

        await _profiles.CreateProfileAsync(userId, "Gabriel", Theme.Dark);

        var response = await _client.GetAsync("/profiles/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var profile = await response.Content.ReadFromJsonAsync<ProfileDto>(TestJson.DefaultOptions, TestContext.Current.CancellationToken);
        profile.ShouldNotBeNull();
        profile.IsOnboarded.ShouldBeTrue();
        profile.Email.ShouldBe(email);
        profile.DisplayName.ShouldBe("Gabriel");
        profile.Theme.ShouldBe(Theme.Dark);
    }

    [Fact]
    public async Task GettingAProfileBeforeOnboardingReturnsItAsNotOnboarded()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";
        _client.DefaultRequestHeaders.Authorization = TestTokens.Bearer(userId, email);

        var response = await _client.GetAsync("/profiles/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var profile = await response.Content.ReadFromJsonAsync<ProfileDto>(TestJson.DefaultOptions, TestContext.Current.CancellationToken);
        profile.ShouldNotBeNull();
        profile.IsOnboarded.ShouldBeFalse();
        profile.Email.ShouldBe(email);
        profile.DisplayName.ShouldBeNull();
        profile.Theme.ShouldBe(Theme.System);
    }

    [Fact]
    public async Task GettingAProfileWithoutATokenIsRejected()
    {
        var response = await _client.GetAsync("/profiles/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
