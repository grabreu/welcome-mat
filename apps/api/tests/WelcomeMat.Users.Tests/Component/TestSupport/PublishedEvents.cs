using System.Collections.Concurrent;
using Mediator;
using NSubstitute;

namespace WelcomeMat.Users.Tests.Component.TestSupport;

public sealed class PublishedEvents
{
    private readonly ConcurrentQueue<INotification> _events = new();

    public PublishedEvents()
    {
        Publisher = Substitute.For<IPublisher>();

#pragma warning disable CA2012 // Substitute configuration: the ValueTask is never consumed.
        Publisher.Publish(Arg.Do<INotification>(_events.Enqueue), Arg.Any<CancellationToken>());
#pragma warning restore CA2012
    }

    public IPublisher Publisher { get; }

    public IEnumerable<T> Of<T>() where T : INotification => _events.OfType<T>();
}
