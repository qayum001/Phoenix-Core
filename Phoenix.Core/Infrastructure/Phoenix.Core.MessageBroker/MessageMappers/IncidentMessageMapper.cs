using Phoenix.Core.Domain.Incidents;
using Phoenix.Core.MessageBroker.Exceptions;
using Phoenix.Core.MessageBroker.Messages;

namespace Phoenix.Core.MessageBroker.MessageMappers;

public class IncidentMessageMapper : IMessageMapper
{
    public Type MessageType { get; } = typeof(Incident);
    public object GetMessage<T>(T message)
    {
        return new IncidentMessage(message as Incident
                                    ?? throw new UncoveredMessageTypeException());
    }
}
