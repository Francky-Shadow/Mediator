namespace Mediator.Abstractions
{
    // Marker interface for events/notifications
    public interface INotification
    {
    }

    public interface INotificationHandler<TNotification> where TNotification : INotification
    {
        Task Handle(TNotification notification, CancellationToken cancellationToken);
    }
}

