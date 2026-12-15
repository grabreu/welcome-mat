using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WelcomeMat.Modules.Profiles.Features;
using WelcomeMat.Modules.Profiles.Persistence;

namespace WelcomeMat.Modules.Profiles;

public static class ProfilesModule
{
    public static IHostApplicationBuilder AddProfilesModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;

        services.AddDbContext<ProfilesDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"), sqlServer => sqlServer
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, ProfilesDbContext.Schema)
                .EnableRetryOnFailure()));

        services.AddScoped<IValidator<CompleteOnboardingCommand>, CompleteOnboardingValidator>();

        return builder;
    }

    public static IEndpointRouteBuilder MapProfilesModule(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/profiles").WithTags("Profiles");

        group.MapGetProfileEndpoint();
        group.MapCompleteOnboardingEndpoint();

        return app;
    }
}
