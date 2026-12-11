using Mediator;

namespace WelcomeMat.Modules.Identity.Contracts.Events;

public record EmailSignInStartedEvent(string Email, string Code) : INotification;
