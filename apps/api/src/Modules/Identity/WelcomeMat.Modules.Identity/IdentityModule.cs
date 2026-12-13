using System.Threading.RateLimiting;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WelcomeMat.Modules.Identity.Domain;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Identity.Persistence;

namespace WelcomeMat.Modules.Identity;

public static class IdentityModule
{
    public const string EmailSendingRateLimitPolicy = "identity-email-sending";

    public static IHostApplicationBuilder AddIdentityModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var connectionString = builder.Configuration.GetConnectionString("SqlServer");
        var permitLimit = builder.Configuration.GetValue("Modules:Identity:RateLimits:EmailSending:PermitLimit", 5);

        services.AddDbContext<AppIdentityDbContext>(options =>
            options.UseSqlServer(connectionString, sqlServer => sqlServer
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, AppIdentityDbContext.Schema)
                .EnableRetryOnFailure()));

        services.AddDataProtection();

        services
            .AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
            .AddEntityFrameworkStores<AppIdentityDbContext>()
            .AddDefaultTokenProviders();

        services.AddRateLimiter(options =>
        {
            options.AddPolicy(EmailSendingRateLimitPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                    }));
        });

        services.AddScoped<IValidator<StartEmailSignInCommand>, StartEmailSignInValidator>();

        return builder;
    }

    public static IEndpointRouteBuilder MapIdentityModule(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/identity").WithTags("Identity");

        group.MapStartEmailSignInEndpoint();

        return app;
    }
}
