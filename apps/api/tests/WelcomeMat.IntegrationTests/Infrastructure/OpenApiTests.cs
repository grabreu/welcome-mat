using System.Net;
using Shouldly;
using WelcomeMat.IntegrationTests.TestSupport;

namespace WelcomeMat.IntegrationTests.Infrastructure;

[Collection(nameof(IntegrationCollectionFixture))]
public class OpenApiTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task TheOpenApiDocumentIsAvailable()
    {
        var response = await _client.GetAsync("/openapi/v1.json", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
