using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

public class CompleteOnboardingTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly JsonSerializerOptions _jsonSerializerOptions = factory.Services.GetRequiredService<IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions>>().Value.SerializerOptions;
    private readonly ITokenService _tokenService = factory.Services.GetRequiredService<ITokenService>();

    [Fact]
    public async Task CompletingOnboardingSavesTheProfile()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";

        var token = _tokenService.GenerateToken(new ApplicationUser { Id = userId, Email = email });
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest("Gabriel", Theme.Dark),
            _jsonSerializerOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ProfilesDbContext>();
        var profile = await dbContext.Profiles.SingleAsync(x => x.UserId == userId, TestContext.Current.CancellationToken);
        profile.DisplayName.ShouldBe("Gabriel");
        profile.Theme.ShouldBe(Theme.Dark);
    }

    [Fact]
    public async Task CompletingOnboardingTrimsTheDisplayName()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";

        var token = _tokenService.GenerateToken(new ApplicationUser { Id = userId, Email = email });
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest(" Gabriel ", Theme.Dark),
            _jsonSerializerOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        await using var scope = Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ProfilesDbContext>();
        var profile = await dbContext.Profiles.SingleAsync(x => x.UserId == userId, TestContext.Current.CancellationToken);
        profile.DisplayName.ShouldBe("Gabriel");
    }

    [Fact]
    public async Task CompletingOnboardingWithoutATokenIsRejected()
    {
        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest("Gabriel", Theme.Dark),
            _jsonSerializerOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingOnboardingWithInvalidDataIsRejected()
    {
        var userId = Guid.NewGuid();
        var email = $"{userId}@example.com";

        var token = _tokenService.GenerateToken(new ApplicationUser { Id = userId, Email = email });
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest(string.Empty, Theme.Dark),
            _jsonSerializerOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("DisplayName");
    }

    [Fact]
    public async Task CompletingOnboardingForAnAlreadyOnboardedUserIsRejected()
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

        var response = await _client.PostAsJsonAsync(
            "/profiles/me/onboarding",
            new CompleteOnboardingRequest("Maria", Theme.Light),
            _jsonSerializerOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ProfilesDbContext>();
            var profile = await dbContext.Profiles.SingleAsync(x => x.UserId == userId, TestContext.Current.CancellationToken);
            profile.DisplayName.ShouldBe("Gabriel");
            profile.Theme.ShouldBe(Theme.Dark);
        }
    }
}
