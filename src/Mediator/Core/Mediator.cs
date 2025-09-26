using System.Reflection;
using Mediator.Abstractions;

namespace Mediator.Core
{
    public sealed class Mediator : IMediator
    {
        private readonly IServiceProvider _serviceProvider;

        public Mediator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default)
        {
            var handlerType = typeof(IRequestHandler<>).MakeGenericType(request.GetType());
            var handler = _serviceProvider.GetService(handlerType)
                          ?? throw new InvalidOperationException($"No handler registered for {request.GetType().Name}");

            var handleMethod = handlerType.GetMethod("Handle", BindingFlags.Instance | BindingFlags.Public)
                               ?? throw new MissingMethodException(handlerType.Name, "Handle");

            var result = handleMethod.Invoke(handler, new object[] { request, cancellationToken });
            return (Task)result!;
        }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = _serviceProvider.GetService(handlerType)
                          ?? throw new InvalidOperationException($"No handler registered for {request.GetType().Name} -> {typeof(TResponse).Name}");

            var handleMethod = handlerType.GetMethod("Handle", BindingFlags.Instance | BindingFlags.Public)
                               ?? throw new MissingMethodException(handlerType.Name, "Handle");

            var result = handleMethod.Invoke(handler, new object[] { request, cancellationToken });
            return await (Task<TResponse>)result!;
        }

        public async Task Publish(INotification notification, CancellationToken cancellationToken = default)
        {
            var notificationType = notification.GetType();
            var handlerType = typeof(INotificationHandler<>).MakeGenericType(notificationType);
            var handlers = (IEnumerable<object>?)_serviceProvider.GetService(typeof(IEnumerable<>).MakeGenericType(handlerType))
                           ?? Enumerable.Empty<object>();

            foreach (var handler in handlers)
            {
                var handleMethod = handler.GetType().GetMethod("Handle", BindingFlags.Instance | BindingFlags.Public)
                                   ?? throw new MissingMethodException(handler.GetType().Name, "Handle");
                var task = (Task)handleMethod.Invoke(handler, new object[] { notification, cancellationToken })!;
                await task.ConfigureAwait(false);
            }
        }
    }
}

