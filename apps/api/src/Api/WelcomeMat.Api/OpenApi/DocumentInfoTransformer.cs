using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace WelcomeMat.Api.OpenApi;

public class DocumentInfoTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo
        {
            Title = "WelcomeMat API",
            Version = "v1",
            Description = "Passwordless sign-in and onboarding with ASP.NET Core Identity, JWT and a Flutter client.",
            Contact = new OpenApiContact
            {
                Name = "Gabriel Abreu",
                Url = new Uri("https://grabreu.dev")
            }
        };

        return Task.CompletedTask;
    }
}
