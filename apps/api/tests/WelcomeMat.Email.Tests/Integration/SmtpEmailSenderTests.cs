using MailKit.Security;
using Microsoft.Extensions.Options;
using Shouldly;
using Testcontainers.Mailpit;

namespace WelcomeMat.Email.Tests.Integration;

public class SmtpEmailSenderTests
{
    [Fact]
    public async Task SendsTheMessageToTheRecipient()
    {
        await using var mailpit = new MailpitBuilder("axllent/mailpit:latest").Build();
        await mailpit.StartAsync(TestContext.Current.CancellationToken);

        var options = Options.Create(new EmailOptions
        {
            Host = mailpit.Hostname,
            Port = mailpit.SmtpPort,
            Security = SecureSocketOptions.None,
            FromAddress = "no-reply@welcome-mat.local"
        });

        var sender = new SmtpEmailSender(options);

        using var api = new HttpClient { BaseAddress = new Uri(mailpit.GetWebAddress()) };

        var email = $"{Guid.CreateVersion7()}@example.com";

        await sender.SendAsync(
            new EmailMessage(email, "Subject", "<p>Body</p>"),
            TestContext.Current.CancellationToken);

        var search = await api.GetFromJsonAsync<SearchResult>(
            $"/api/v1/search?query=to:{email}",
            TestContext.Current.CancellationToken);
        var id = search.ShouldNotBeNull().Messages.ShouldHaveSingleItem().Id;
        var received = await api.GetFromJsonAsync<ReceivedMessage>(
            $"/api/v1/message/{id}",
            TestContext.Current.CancellationToken);

        received.ShouldNotBeNull();
        received.Subject.ShouldBe("Subject");
        received.From.Address.ShouldBe("no-reply@welcome-mat.local");
        received.Html.ShouldContain("<p>Body</p>");
    }

    private sealed record SearchResult(List<SearchItem> Messages);
    private sealed record SearchItem(string Id);
    private sealed record ReceivedMessage(string Subject, Mailbox From, string Html);
    private sealed record Mailbox(string Address);
}
