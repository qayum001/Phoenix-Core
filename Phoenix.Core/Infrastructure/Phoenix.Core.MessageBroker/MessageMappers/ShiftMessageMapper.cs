using Phoenix.Core.Domain.Shifts;
using Phoenix.Core.MessageBroker.Exceptions;
using Phoenix.Core.MessageBroker.Messages;

namespace Phoenix.Core.MessageBroker.MessageMappers;

public class ShiftMessageMapper : IMessageMapper
{
    public Type MessageType { get; } = typeof(Shift);
    public object GetMessage<T>(T message)
    { 
        return new ShiftMessage(message as Shift
                                ?? throw new UncoveredMessageTypeException());
    }
}