using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;

namespace WelcomeMat.Modules.Notifications;

public static class NotificationsModule
{
    public static IHostApplicationBuilder AddNotificationsModule(this IHostApplicationBuilder builder)
    {
        return builder;
    }

    public static IEndpointRouteBuilder MapNotificationsModule(this IEndpointRouteBuilder api)
    {
        return api;
    }
}
