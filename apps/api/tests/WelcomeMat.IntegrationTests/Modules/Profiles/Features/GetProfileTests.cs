using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;
using WelcomeMat.Modules.Identity.Domain;
using WelcomeMat.Modules.Identity.Services;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Features;
using WelcomeMat.Modules.Profiles.Persistence;

namespace WelcomeMat.IntegrationTests.Modules.Profiles.Features;

public class GetProfileTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly JsonSerializerOptions _jsonSerializerOptions = factory.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
    private readonly ITokenService _tokenService = factory.Services.GetRequiredService<ITokenService>();

    [Fact]
    public async Task GettingAProfileReturnsItsDetails()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ProfilesDbContext>();
            dbContext.Profiles.Add(new Profile { UserId = userId, DisplayName = "Gabriel", Theme = Theme.Dark });
            await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var token = _tokenService.GenerateToken(new ApplicationUser { Id = userId, Email = email });
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var response = await _client.GetAsync(
            "/profiles/me",
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var profile = await response.Content.ReadFromJsonAsync<ProfileDto>(_jsonSerializerOptions, TestContext.Current.CancellationToken);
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

        var token = _tokenService.GenerateToken(new ApplicationUser { Id = userId, Email = email });
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var response = await _client.GetAsync(
            "/profiles/me",
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var profile = await response.Content.ReadFromJsonAsync<ProfileDto>(_jsonSerializerOptions, TestContext.Current.CancellationToken);
        profile.ShouldNotBeNull();
        profile.IsOnboarded.ShouldBeFalse();
        profile.Email.ShouldBe(email);
        profile.DisplayName.ShouldBeNull();
        profile.Theme.ShouldBe(Theme.System);
    }

    [Fact]
    public async Task GettingAProfileWithoutATokenIsRejected()
    {
        var response = await _client.GetAsync(
            "/profiles/me",
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
