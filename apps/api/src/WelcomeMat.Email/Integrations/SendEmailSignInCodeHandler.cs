using Mediator;
using WelcomeMat.Users.Contracts.Events;

namespace WelcomeMat.Email.Integrations;

public sealed class SendEmailSignInCodeHandler(EmailDispatcher dispatcher) : INotificationHandler<EmailSignInStartedEvent>
{
    public async ValueTask Handle(EmailSignInStartedEvent notification, CancellationToken cancellationToken)
    {
        var message = EmailTemplates.SignInCode(notification.Email, notification.Code);
        await dispatcher.SendAsync(message, cancellationToken);
    }
}
