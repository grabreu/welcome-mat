using System.Threading.RateLimiting;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WelcomeMat.Modules.Identity.Domain;
using WelcomeMat.Modules.Identity.Features;
using WelcomeMat.Modules.Identity.Persistence;
using WelcomeMat.Modules.Identity.Services;

namespace WelcomeMat.Modules.Identity;

public static class IdentityModule
{
    public const string StartEmailSignInRateLimitPolicy = "identity-start-email-sign-in";
    public const string CompleteEmailSignInRateLimitPolicy = "identity-complete-email-sign-in";

    public static IHostApplicationBuilder AddIdentityModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;

        services.AddDbContext<AppIdentityDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"), sqlServer => sqlServer
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, AppIdentityDbContext.Schema)
                .EnableRetryOnFailure()));

        services.AddDataProtection();
        services.AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
            .AddEntityFrameworkStores<AppIdentityDbContext>()
            .AddDefaultTokenProviders();

        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddScoped<ITokenService, TokenService>();

        services.AddRateLimiter(options =>
        {
            options.AddIpFixedWindowPolicy(StartEmailSignInRateLimitPolicy, builder.Configuration.GetValue("Modules:Identity:RateLimits:StartEmailSignIn:PermitLimit", 5));
            options.AddIpFixedWindowPolicy(CompleteEmailSignInRateLimitPolicy, builder.Configuration.GetValue("Modules:Identity:RateLimits:CompleteEmailSignIn:PermitLimit", 10));
        });

        services.AddScoped<IValidator<StartEmailSignInCommand>, StartEmailSignInValidator>();
        services.AddScoped<IValidator<CompleteEmailSignInCommand>, CompleteEmailSignInValidator>();

        return builder;
    }

    public static IEndpointRouteBuilder MapIdentityModule(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/identity").WithTags("Identity");

        group.MapStartEmailSignInEndpoint();
        group.MapCompleteEmailSignInEndpoint();

        return app;
    }

    private static void AddIpFixedWindowPolicy(this RateLimiterOptions options, string name, int permitLimit)
    {
        options.AddPolicy(name, context =>
            RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                }));
    }
}
