using Microsoft.Extensions.DependencyInjection;

namespace BookingSystem.Shared.Mediator;

public class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var requestType = request.GetType();

        if (typeof(TResponse) == typeof(Unit))
        {
            var handlerType = typeof(IRequestHandler<>).MakeGenericType(requestType);
            var handler = _serviceProvider.GetRequiredService(handlerType);
            var handleMethod = handlerType.GetMethod(nameof(IRequestHandler<IRequest>.Handle))!;

            await (Task)handleMethod.Invoke(handler, new object[] { request, cancellationToken })!;

            return (TResponse)(object)Unit.Value;
        }

        var genericHandlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
        var genericHandler = _serviceProvider.GetRequiredService(genericHandlerType);
        var genericHandleMethod = genericHandlerType.GetMethod(nameof(IRequestHandler<IRequest<object>, object>.Handle))!;

        return await (Task<TResponse>)genericHandleMethod.Invoke(genericHandler, new object[] { request, cancellationToken })!;
    }

    public async Task Publish(INotification notification, CancellationToken cancellationToken = default)
    {
        var notificationType = notification.GetType();
        var handlerType = typeof(INotificationHandler<>).MakeGenericType(notificationType);
        var handleMethod = handlerType.GetMethod(nameof(INotificationHandler<INotification>.Handle))!;

        var handlers = _serviceProvider.GetServices(handlerType);

        foreach (var handler in handlers)
        {
            await (Task)handleMethod.Invoke(handler, new object[] { notification, cancellationToken })!;
        }
    }
}
