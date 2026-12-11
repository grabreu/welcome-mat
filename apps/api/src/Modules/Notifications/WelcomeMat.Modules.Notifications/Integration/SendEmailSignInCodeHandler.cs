using Mediator;
using WelcomeMat.Modules.Identity.Contracts.Events;
using WelcomeMat.Modules.Notifications.Email;

namespace WelcomeMat.Modules.Notifications.Integration;

public class SendEmailSignInCodeHandler(IEmailSender emailSender) : INotificationHandler<EmailSignInStartedEvent>
{
    public async ValueTask Handle(EmailSignInStartedEvent notification, CancellationToken cancellationToken)
    {
        var message = new EmailMessage(
            notification.Email,
            "Your Welcome Mat sign-in code",
            $"<p>Your sign-in code is <strong>{notification.Code}</strong>.</p>");

        await emailSender.SendAsync(message, cancellationToken);
    }
}
