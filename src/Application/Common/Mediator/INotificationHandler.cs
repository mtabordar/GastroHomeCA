using GastroHomeCA.Domain.Common;

namespace GastroHomeCA.Application.Common.Mediator;

public interface INotificationHandler<TNotification>
    where TNotification : INotification
{
    Task Handle(TNotification notification, CancellationToken cancellationToken);
}