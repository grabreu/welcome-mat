using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace WelcomeMat.Api.OpenApi;

public sealed class DocumentInfoTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo
        {
            Title = "Welcome Mat API",
            Version = "v1",
            Description = "Passwordless sign-in and onboarding with ASP.NET Core Identity and JWT.",
            Contact = new OpenApiContact
            {
                Name = "Gabriel Abreu",
                Url = new Uri("https://grabreu.dev")
            }
        };

        return Task.CompletedTask;
    }
}
