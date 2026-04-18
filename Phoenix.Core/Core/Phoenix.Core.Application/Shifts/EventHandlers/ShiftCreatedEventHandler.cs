using MediatR;
using Phoenix.Core.Application.Common.Services;
using Phoenix.Core.Domain.Events;

namespace Phoenix.Core.Application.Shifts.EventHandlers;

public class ShiftCreatedEventHandler(IMessageProducer messageProducer) : INotificationHandler<ShiftCreatedDomainEvent>
{
    public async Task Handle(ShiftCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
       await messageProducer.ProduceMessageAsync(notification.Shift);
    }
}