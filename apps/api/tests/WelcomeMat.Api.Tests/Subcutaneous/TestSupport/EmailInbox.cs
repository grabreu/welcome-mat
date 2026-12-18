using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using NSubstitute;
using WelcomeMat.Email;

namespace WelcomeMat.Api.Tests.Subcutaneous.TestSupport;

public sealed partial class EmailInbox
{
    private readonly ConcurrentQueue<EmailMessage> _messages = new();

    public EmailInbox()
    {
        Sender = Substitute.For<IEmailSender>();
        Sender.SendAsync(Arg.Do<EmailMessage>(_messages.Enqueue), Arg.Any<CancellationToken>());
    }

    public IEmailSender Sender { get; }

    public string CodeSentTo(string email)
    {
        var message = _messages.Last(m => m.To == email);
        return CodeRegex().Match(message.HtmlBody).Value;
    }

    [GeneratedRegex(@"\b\d{6}\b")]
    private static partial Regex CodeRegex();
}
