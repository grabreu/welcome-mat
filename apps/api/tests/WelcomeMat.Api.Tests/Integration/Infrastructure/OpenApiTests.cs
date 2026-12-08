using System.Net;
using Shouldly;

namespace WelcomeMat.Api.Tests.Integration.Infrastructure;

[Collection(nameof(IntegrationTests))]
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
