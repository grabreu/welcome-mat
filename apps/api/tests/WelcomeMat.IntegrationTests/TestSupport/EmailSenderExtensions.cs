using System.Text.RegularExpressions;
using NSubstitute;
using WelcomeMat.Modules.Notifications.Email;

namespace WelcomeMat.IntegrationTests.TestSupport;

public static partial class EmailSenderExtensions
{
    public static string SentCode(this IEmailSender emailSender)
    {
        var message = emailSender.ReceivedCalls()
            .SelectMany(call => call.GetArguments())
            .OfType<EmailMessage>()
            .Single();

        var match = CodeRegex.Match(message.HtmlBody);

        return match.Success
            ? match.Value
            : throw new InvalidOperationException($"No code found in the email sent to {message.To}.");
    }

    [GeneratedRegex(@"\b\d{6}\b")]
    private static partial Regex CodeRegex { get; }
}
