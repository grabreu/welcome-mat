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
using WelcomeMat.Modules.Identity.Services;

namespace WelcomeMat.Modules.Identity;

public static class IdentityModule
{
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

        services.AddSingleton<ITokenService, TokenService>();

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
}
