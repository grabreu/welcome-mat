using System.Net;
using Shouldly;
using WelcomeMat.Api.Tests.Subcutaneous.TestSupport;

namespace WelcomeMat.Api.Tests.Subcutaneous.Configuration;

[Collection(nameof(SubcutaneousCollectionFixture))]
public class AuthorizationTests(WelcomeMatWebApplicationFactory factory)
{
    [Theory]
    [InlineData("GET", "/users/me")]
    [InlineData("POST", "/users/me/onboarding")]
    public async Task ProtectedEndpointsRejectAnonymousRequests(string method, string path)
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
