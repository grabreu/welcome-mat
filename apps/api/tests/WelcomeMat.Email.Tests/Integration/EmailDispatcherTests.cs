using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shouldly;
using Testcontainers.MsSql;
using WelcomeMat.Email.Data;

namespace WelcomeMat.Email.Tests.Integration;

public class EmailDispatcherTests
{
    [Fact]
    public async Task SendingStopsAtTheDailyLimit()
    {
        await using var sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();
        await sqlServer.StartAsync(TestContext.Current.CancellationToken);

        await using var context = new EmailDbContext(new DbContextOptionsBuilder<EmailDbContext>()
            .UseSqlServer(sqlServer.GetConnectionString())
            .Options);
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);

        context.SentEmails.Add(new SentEmail("yesterday@example.com", DateTimeOffset.UtcNow.AddDays(-1)));
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var sender = Substitute.For<IEmailSender>();

        var dispatcher = new EmailDispatcher(
            sender,
            context,
            Options.Create(new EmailOptions { DailyLimit = 1 }),
            TimeProvider.System,
            NullLogger<EmailDispatcher>.Instance);

        var message = new EmailMessage("ana@example.com", "Subject", "<p>Body</p>");

        await dispatcher.SendAsync(message, TestContext.Current.CancellationToken);

        await Should.ThrowAsync<EmailUnavailableException>(
            () => dispatcher.SendAsync(message, TestContext.Current.CancellationToken));

        await sender.Received(1).SendAsync(message, Arg.Any<CancellationToken>());
    }
}
