namespace Phoenix.Core.MessageBroker.MessageMappers;

public interface IMessageMapper
{
    Type MessageType { get; } 
    object GetMessage<T>(T message);
}