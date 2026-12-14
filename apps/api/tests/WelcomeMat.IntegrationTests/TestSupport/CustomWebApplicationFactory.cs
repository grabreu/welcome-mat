using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using Testcontainers.MsSql;
using WelcomeMat.Modules.Identity.Persistence;
using WelcomeMat.Modules.Notifications.Email;
using WelcomeMat.Modules.Profiles.Persistence;

namespace WelcomeMat.IntegrationTests.TestSupport;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();
    private readonly IEmailSender _emailSender = Substitute.For<IEmailSender>();

    public async ValueTask InitializeAsync()
    {
        await _sqlServer.StartAsync();

        using var scope = Services.CreateScope();

        var identityDbContext = scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();
        await identityDbContext.Database.MigrateAsync();

        var profilesDbContext = scope.ServiceProvider.GetRequiredService<ProfilesDbContext>();
        await profilesDbContext.Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:SqlServer", _sqlServer.GetConnectionString());
        builder.UseSetting("Modules:Identity:Jwt:SigningKey", "integration-tests-signing-key-not-a-secret");
        builder.UseSetting("Modules:Identity:RateLimits:StartEmailSignIn:PermitLimit", "1000");
        builder.UseSetting("Modules:Identity:RateLimits:CompleteEmailSignIn:PermitLimit", "1000");

        builder.ConfigureTestServices(services =>
        {
            services.Replace(ServiceDescriptor.Singleton(_emailSender));
        });
    }

    public async ValueTask ResetStateAsync()
    {
        _emailSender.ClearReceivedCalls();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _sqlServer.DisposeAsync();
    }
}
