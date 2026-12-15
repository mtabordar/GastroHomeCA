using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace GastroHomeCA.Application.Common.Mediator;

public class Mediator(IServiceProvider serviceProvider) : IMediator
{
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var method = typeof(Mediator)
            .GetMethod(nameof(SendCore), BindingFlags.NonPublic | BindingFlags.Instance)!
            .MakeGenericMethod(request.GetType(), typeof(TResponse));

        return await (Task<TResponse>)method.Invoke(this, [request, cancellationToken])!;
    }

    public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : Domain.Common.INotification
    {
        var handlers = serviceProvider
            .GetServices(typeof(INotificationHandler<>).MakeGenericType(typeof(TNotification)))
            .Cast<INotificationHandler<TNotification>>();

        return Task.WhenAll(handlers.Select(handler => handler.Handle(notification, cancellationToken)));
    }

    private async Task<TResponse> SendCore<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        foreach (var preProcessor in serviceProvider
                     .GetServices(typeof(IRequestPreProcessor<TRequest>))
                     .Cast<IRequestPreProcessor<TRequest>>())
        {
            await preProcessor.Process(request, cancellationToken);
        }

        RequestHandlerDelegate<TResponse> next;

        if (typeof(TResponse) == typeof(Unit))
        {
            var handlerType = typeof(IRequestHandler<>).MakeGenericType(typeof(TRequest));
            var handler = serviceProvider.GetRequiredService(handlerType);
            var handleMethod = handlerType.GetMethod("Handle")!;

            next = async () =>
            {
                await (Task)handleMethod.Invoke(handler, [request, cancellationToken])!;
                return (TResponse)(object)Unit.Value;
            };
        }
        else
        {
            var handler = (IRequestHandler<TRequest, TResponse>)serviceProvider
                .GetRequiredService(typeof(IRequestHandler<,>).MakeGenericType(typeof(TRequest), typeof(TResponse)));

            next = () => handler.Handle(request, cancellationToken);
        }

        var behaviors = serviceProvider
            .GetServices(typeof(IPipelineBehavior<,>).MakeGenericType(typeof(TRequest), typeof(TResponse)))
            .Cast<IPipelineBehavior<TRequest, TResponse>>()
            .Reverse()
            .ToList();

        foreach (var behavior in behaviors)
        {
            var inner = next;
            next = () => behavior.Handle(request, inner, cancellationToken);
        }

        return await next();
    }
}