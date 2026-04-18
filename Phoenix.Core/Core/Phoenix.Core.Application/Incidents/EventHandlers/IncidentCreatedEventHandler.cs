using MediatR;
using Phoenix.Core.Application.Common.Services;
using Phoenix.Core.Domain.Incidents.Events;

namespace Phoenix.Core.Application.Incidents.EventHandlers;

public class IncidentCreatedEventHandler(IMessageProducer messageProducer) : INotificationHandler<IncidentCreatedDomainEvent>
{
    public async Task Handle(IncidentCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        await messageProducer.ProduceMessageAsync(notification.Incident);
    }
}