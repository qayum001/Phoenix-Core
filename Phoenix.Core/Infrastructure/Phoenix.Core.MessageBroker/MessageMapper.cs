using Phoenix.Core.MessageBroker.Exceptions;
using Phoenix.Core.MessageBroker.MessageMappers;

namespace Phoenix.Core.MessageBroker;

public class MessageMapper
{
    private readonly Dictionary<Type, IMessageMapper> _messageMappers = [];
    public MessageMapper()
    {
        RegisterMessageMappers();
    }
    
    private void RegisterMessageMappers()
    {
        var assembly = typeof(MessageMapper).Assembly;

        var mapperTypes = assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IMessageMapper)
                .IsAssignableFrom(t)).ToArray();

        foreach (var mapperType in mapperTypes)
        {
            if (Activator.CreateInstance(mapperType) is IMessageMapper mapper)
                _messageMappers.Add(mapper.GetType(), mapper);
        }
    }
    
    public object ConvertToMessage<T>(T message)
    {
        var mapper = _messageMappers[typeof(T)]
                     ?? throw new UncoveredMessageTypeException($"No mapper found for message type {typeof(T)}");
        return mapper.GetMessage(message);
    }
}