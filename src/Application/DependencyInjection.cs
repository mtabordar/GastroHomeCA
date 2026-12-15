using System.Reflection;
using GastroHomeCA.Application.Common.Behaviours;
using Microsoft.Extensions.Hosting;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    private static readonly Type[] HandlerInterfaceTypes =
    [
        typeof(IRequestHandler<,>),
        typeof(IRequestHandler<>),
        typeof(INotificationHandler<>)
    ];

    public static void AddApplicationServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddAutoMapper(cfg =>
            cfg.AddMaps(Assembly.GetExecutingAssembly()));

        builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        builder.Services.AddScoped<IMediator, Mediator>();
        builder.Services.AddScoped<ISender>(sp => sp.GetRequiredService<IMediator>());

        builder.Services.AddScoped(typeof(IRequestPreProcessor<>), typeof(LoggingBehaviour<>));
        builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
        builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));

        foreach (var handlerType in Assembly.GetExecutingAssembly().GetTypes()
                     .Where(t => t is { IsClass: true, IsAbstract: false }))
        {
            foreach (var interfaceType in handlerType.GetInterfaces()
                         .Where(i => i.IsGenericType &&
                             HandlerInterfaceTypes.Contains(i.GetGenericTypeDefinition())))
            {
                builder.Services.AddScoped(interfaceType, handlerType);
            }
        }
    }
}