using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WelcomeMat.Modules.Identity.Persistence;

namespace WelcomeMat.Modules.Identity;

public static class IdentityModule
{
    public static IHostApplicationBuilder AddIdentityModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var connectionString = builder.Configuration.GetConnectionString("SqlServer");

        services.AddDbContext<AppIdentityDbContext>(options =>
            options.UseSqlServer(connectionString, sqlServer => sqlServer
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, AppIdentityDbContext.Schema)
                .EnableRetryOnFailure()));

        return builder;
    }

    public static IEndpointRouteBuilder MapIdentityModule(this IEndpointRouteBuilder api)
    {
        return api;
    }
}
