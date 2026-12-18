using Mediator;

namespace WelcomeMat.Users.Contracts.Events;

public sealed record EmailSignInStartedEvent(string Email, string Code) : INotification;
