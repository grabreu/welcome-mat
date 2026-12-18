using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Testcontainers.MsSql;
using WelcomeMat.Users.Data;
using WelcomeMat.Users.Features;

namespace WelcomeMat.Users.Tests.Component.TestSupport;

public sealed class UsersComponentFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();
    private IHost _host = null!;

    public async ValueTask InitializeAsync()
    {
        await _sqlServer.StartAsync();

        var builder = Host.CreateApplicationBuilder();

        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:SqlServer"] = _sqlServer.GetConnectionString(),
            ["Jwt:Issuer"] = "component-tests",
            ["Jwt:Audience"] = "component-tests",
            ["Jwt:SigningKey"] = "a-test-signing-key-with-at-least-32-characters",
        });

        builder.Services.AddDataProtection();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<PublishedEvents>();
        builder.Services.AddSingleton(sp => sp.GetRequiredService<PublishedEvents>().Publisher);

        builder.Services.AddScoped<StartEmailSignInHandler>();
        builder.Services.AddScoped<CompleteEmailSignInHandler>();
        builder.Services.AddScoped<CompleteOnboardingHandler>();
        builder.Services.AddScoped<GetCurrentUserHandler>();

        builder.Services.AddUsersModule();

        _host = builder.Build();

        await _host.StartAsync();

        await using var scope = _host.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<UsersDbContext>().Database.MigrateAsync();
    }

    public AsyncServiceScope CreateScope() => _host.Services.CreateAsyncScope();

    public async ValueTask DisposeAsync()
    {
        await _host.StopAsync();
        _host.Dispose();

        await _sqlServer.DisposeAsync();
    }
}
