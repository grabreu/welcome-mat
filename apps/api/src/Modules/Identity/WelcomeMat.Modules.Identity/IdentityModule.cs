using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;

namespace WelcomeMat.Modules.Identity;

public static class IdentityModule
{
    public static IHostApplicationBuilder AddIdentityModule(this IHostApplicationBuilder builder)
    {
        return builder;
    }

    public static IEndpointRouteBuilder MapIdentityModule(this IEndpointRouteBuilder api)
    {
        return api;
    }
}
