using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;

namespace WelcomeMat.Modules.Profiles;

public static class ProfilesModule
{
    public static IHostApplicationBuilder AddProfilesModule(this IHostApplicationBuilder builder)
    {
        return builder;
    }

    public static IEndpointRouteBuilder MapProfilesModule(this IEndpointRouteBuilder api)
    {
        return api;
    }
}
