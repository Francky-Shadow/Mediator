using Mediator.Abstractions;

namespace Mediator.Core
{
    public interface IMediator
    {
        Task Send(IRequest request, CancellationToken cancellationToken = default);
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
        Task Publish(INotification notification, CancellationToken cancellationToken = default);
    }
}

