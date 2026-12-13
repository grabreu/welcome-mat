using System.Net;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;

namespace WelcomeMat.IntegrationTests.Infrastructure;

public class HealthTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task LivenessIsHealthy()
    {
        var response = await _client.GetAsync("/health/live", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ReadinessIsHealthy()
    {
        var response = await _client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
